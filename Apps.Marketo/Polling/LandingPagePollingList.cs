using RestSharp;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.Sdk.Common.Invocation;
using Apps.Marketo.Dtos.LandingPage;
using Apps.Marketo.Models.Entities.LandingPage;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Polling;

[PollingEventList("Landing pages")]
public class LandingPagePollingList(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On landing page created or updated", "Triggered when a landing page is created or updated")]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<LandingPageDto>>> OnLandingPagesCreatedOrUpdated(
        PollingEventRequest<DateAndProcessedIdsMemory> request)
    {
        return await HandlePolling(request, async () =>
        {
            var restRequest = new RestRequest("/rest/asset/v1/landingPages.json");
            var pages = await Client.Paginate<LandingPageEntity>(restRequest);
            return pages.Select(x => new LandingPageDto(x));
        }, x => x.UpdatedAt, x => x.Id);
    }
}
