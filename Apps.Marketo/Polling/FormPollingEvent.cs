using RestSharp;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.Sdk.Common.Invocation;
using Apps.Marketo.Models.Entities.Form;
using Apps.Marketo.Dtos.Form;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Polling;

[PollingEventList("Forms")]
public class FormPollingEvent(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On form created or updated", "Triggered when a form is created or updated")]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<FormDto>>> OnFormsCreatedOrUpdated(
        PollingEventRequest<DateAndProcessedIdsMemory> request)
    {
        return await HandlePolling(request, async () =>
        {
            var restRequest = new RestRequest("/rest/asset/v1/forms.json");
            var forms = await Client.Paginate<FormEntity>(restRequest);
            return forms.Select(x => new FormDto(x));
        }, x => x.UpdatedAt, x => x.Id);
    }
}
