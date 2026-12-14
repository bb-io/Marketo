using Apps.Marketo.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers;

public class CampaignIdentifier
{
    [Display("Campaign ID"), DataSource(typeof(CampaignDataHandler))]
    public string CampaignId { get; set; } = string.Empty;
}