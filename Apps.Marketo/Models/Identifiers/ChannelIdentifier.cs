using Apps.Marketo.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers;

public class ChannelIdentifier
{
    [Display("Channel name"), DataSource(typeof(ChannelDataHandler))]
    public string ChannelName { get; set; } = string.Empty;
}