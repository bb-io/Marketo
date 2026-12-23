using Apps.Marketo.Constants;
using Apps.Marketo.Dtos.Content;
using Apps.Marketo.Models.Entities.Email;
using Apps.Marketo.Models.Entities.LandingPage;
using Apps.Marketo.Models.Entities.Snippet;
using Apps.Marketo.Models.Identifiers.Optional;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.SDK.Blueprints;
using Blackbird.Applications.Sdk.Common;
using RestSharp;

namespace Apps.Marketo.Polling;

[PollingEventList("Content")]
public class ContentPollingList(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On content approved", "Triggered when an email, a snippet or a landing page is approved")]
    [BlueprintEventDefinition(BlueprintEvent.ContentCreatedOrUpdated)]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<ContentDto>>> OnContentApproved(
        PollingEventRequest<DateAndProcessedIdsMemory> request,
        [PollingEventParameter] OptionalPollingContentTypeIdentifier contentTypesInput,
        [PollingEventParameter] OptionalContentFolderIdentifier folderIdentifier)
    {
        return await HandlePolling(request, async () =>
        {
            contentTypesInput.ApplyDefaultValues();

            var fetchTasks = new List<Task<IEnumerable<ContentDto>>>();

            if (contentTypesInput.ContentTypes!.Contains(ContentTypes.Email))
            {
                fetchTasks.Add(FetchContent<EmailEntity>(
                    "/rest/asset/v1/emails.json",
                    x => new ContentDto(x),
                    folderIdentifier.FolderId));
            }

            if (contentTypesInput.ContentTypes!.Contains(ContentTypes.LandingPage))
            {
                fetchTasks.Add(FetchContent<LandingPageEntity>(
                    "/rest/asset/v1/landingPages.json",
                    x => new ContentDto(x),
                    folderIdentifier.FolderId));
            }

            if (contentTypesInput.ContentTypes!.Contains(ContentTypes.Snippet))
            {
                fetchTasks.Add(FetchContent<SnippetEntity>(
                    "/rest/asset/v1/snippets.json",
                    x => new ContentDto(x),
                    folderIdentifier.FolderId));
            }

            var results = await Task.WhenAll(fetchTasks);
            return results.SelectMany(x => x);
        }, x => x.UpdatedAt, x => $"{x.ContentType}:{x.ContentId}");
    }

    private async Task<IEnumerable<ContentDto>> FetchContent<TEntity>(
        string endpoint,
        Func<TEntity, ContentDto> mapToDto,
        string? folderId)
    {
        var request = new RestRequest(endpoint).AddQueryParameter("status", "approved");

        var entities = await Client.Paginate<TEntity>(request);
        var content = entities.Select(mapToDto);

        return string.IsNullOrEmpty(folderId)
            ? content
            : content.Where(x => x.FolderId == folderId);
    }
}
