using RestSharp;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;
using Apps.Marketo.Models.Entities.Email;
using Apps.Marketo.Dtos.Email;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Polling;

[PollingEventList("Emails")]
public class EmailPollingList(InvocationContext invocationContext) : BasePollingList(invocationContext)
{
    [MultipleEvents, PollingEvent("On email created or updated", "Triggered when an email is created or updated")]
    public async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<EmailDto>>> OnEmailsCreatedOrUpdated(
        PollingEventRequest<DateAndProcessedIdsMemory> request)
    {
        return await HandlePolling(request, async () =>
        {
            var restRequest = new RestRequest("/rest/asset/v1/emails.json");
            var emails = await Client.Paginate<EmailEntity>(restRequest);
            return emails.Select(x => new EmailDto(x));
        }, x => x.UpdatedAt, x => x.Id);
    }
}
