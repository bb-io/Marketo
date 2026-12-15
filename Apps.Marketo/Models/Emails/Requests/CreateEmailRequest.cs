using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Emails.Requests;

public class CreateEmailRequest
{
    [Display("Email name")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? Subject { get; set; }
    [Display("Sender name")]
    public string? SenderName { get; set; }
    [Display("Sender email")]
    public string? SenderEmail { get; set; }
    [Display("Reply email")]
    public string? ReplyEmail { get; set; }
    public bool? Operational { get; set; }
    [Display("Disable open tracking")]
    public bool? DisableOpenTracking { get; set; }
}
