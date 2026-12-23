namespace Apps.Marketo.Polling.Models.Memories;

public class DateAndProcessedIdsMemory
{
    public DateTime LastInteractionDate { get; set; }
    
    public List<string> ProcessedIds { get; set; } = [];
}