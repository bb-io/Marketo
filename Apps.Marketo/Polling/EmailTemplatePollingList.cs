using RestSharp;
using Apps.Marketo.Dtos;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Marketo.Polling;

[PollingEventList("Email templates")]
public class EmailTemplatePollingList(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On email template created or updated", "Triggered when an email template is created or updated")]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<EmailTemplateDto>>> OnEmailTemplatesCreatedOrUpdated(
        PollingEventRequest<DateAndProcessedIdsMemory> request)
    {
        return await HandlePolling(request, async () =>
        {
            var restRequest = new RestRequest("/rest/asset/v1/emailTemplates.json");
            return await Client.Paginate<EmailTemplateDto>(restRequest);
        }, x => x.UpdatedAt, x => x.Id.ToString());
    }
}
