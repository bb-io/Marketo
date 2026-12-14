using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Campaigns.Request;

public class SearchCampaignsRequest
{
    [Display("Name patterns", Description = "Use '*' to represent wildcards in name")]
    public List<string>? NamePatterns { get; set; }
    
    [Display("Exclude programs matched by patterns")]
    public bool? ExcludeMatched { get; set; }
}