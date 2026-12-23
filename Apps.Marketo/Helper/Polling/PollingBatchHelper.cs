using Apps.Marketo.Polling.Models.Memories;

namespace Apps.Marketo.Helper.Polling;

public static class PollingBatchHelper
{
    private const int MaxBatchSize = 100;
    
    public static (List<T> Batch, DateAndProcessedIdsMemory Memory) TakeNextBatch<T>(
        IEnumerable<T> items,
        DateAndProcessedIdsMemory memory,
        Func<T, DateTime> updatedAtSelector,
        Func<T, string> idSelector)
    {
        var cursor = memory.LastInteractionDate.ToUniversalTime();

        var batch = items
            .Select(x => (Item: x, Id: idSelector(x), UpdatedAt: updatedAtSelector(x).ToUniversalTime()))
            .Where(x => x.UpdatedAt > cursor || (x.UpdatedAt == cursor && !memory.ProcessedIds.Contains(x.Id)))
            .OrderBy(x => x.UpdatedAt)
            .Take(MaxBatchSize)
            .ToList();

        if (batch.Count == 0)
            return ([], memory);

        var newCursor = batch[^1].UpdatedAt;
        var idsAtNewCursor = batch.Where(x => x.UpdatedAt == newCursor).Select(x => x.Id);

        var newMemory = new DateAndProcessedIdsMemory
        {
            LastInteractionDate = newCursor,
            ProcessedIds = newCursor == cursor
                ? [.. memory.ProcessedIds, .. idsAtNewCursor]
                : [.. idsAtNewCursor]
        };

        return (batch.Select(x => x.Item).ToList(), newMemory);
    }
}