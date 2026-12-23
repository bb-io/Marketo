using RestSharp;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.Sdk.Common.Invocation;
using Apps.Marketo.Models.Entities.Snippet;
using Apps.Marketo.Dtos.Snippet;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Polling;

[PollingEventList("Snippets")]
public class SnippetPollingList(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On snippet created or updated", "Triggered when a snippet is created or updated")]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<SnippetDto>>> OnSnippetsCreatedOrUpdated(
        PollingEventRequest<DateAndProcessedIdsMemory> request)
    {
        return await HandlePolling(request, async () =>
        {
            var restRequest = new RestRequest("/rest/asset/v1/snippets.json");
            var snippets = await Client.Paginate<SnippetEntity>(restRequest);
            return snippets.Select(x => new SnippetDto(x));
        }, x => x.UpdatedAt, x => x.Id);
    }
}
