using Apps.Marketo.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers.Optional;

public class OptionalChannelIdentifier
{
    [Display("Channel name"), DataSource(typeof(ChannelDataHandler))]
    public string? ChannelName { get; set; }
}