using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Campaigns.Request;

public class CreateCampaignRequest
{
    [Display("Campaign name")]
    public string Name { get; set; } = string.Empty;

    [Display("Campaign description")]
    public string? Description { get; set; }
}