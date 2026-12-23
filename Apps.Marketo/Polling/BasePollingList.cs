using Apps.Marketo.Helper.Polling;
using Apps.Marketo.Invocables;
using Apps.Marketo.Polling.Models.Memories;
using Blackbird.Applications.Sdk.Common.Polling;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Marketo.Polling;

public class BasePollingList(InvocationContext invocationContext) : MarketoInvocable(invocationContext)
{
    protected static async Task<PollingEventResponse<DateAndProcessedIdsMemory, List<T>>> HandlePolling<T>(
        PollingEventRequest<DateAndProcessedIdsMemory> request,
        Func<Task<IEnumerable<T>>> fetchItems,
        Func<T, DateTime> updatedAtSelector,
        Func<T, string> idSelector)
    {
        if (request.Memory is null)
        {
            return new()
            {
                FlyBird = false,
                Memory = new() { LastInteractionDate = DateTime.UtcNow }
            };
        }

        var items = await fetchItems();
        var (batch, memory) = PollingBatchHelper.TakeNextBatch(items, request.Memory, updatedAtSelector, idSelector);

        return new()
        {
            FlyBird = batch.Count > 0,
            Result = batch,
            Memory = memory
        };
    }
}
