using Newtonsoft.Json;

namespace Apps.Marketo.Models.Entities.Channels;

public class ChannelEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
}