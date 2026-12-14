using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Campaigns.Request;

public class UpdateCampaignRequest
{
    [Display("Campaign name")]
    public string? Name { get; set; }

    [Display("Campaign description")]
    public string? Description { get; set; }

    [Display("Campaign max members")]
    public int? MaxMembers { get; set; }
}