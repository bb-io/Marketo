using Apps.Marketo.Dtos;
using Newtonsoft.Json;

namespace Apps.Marketo.Models.Entities.Programs;

public class ProgramEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("channel")]
    public string Channel { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("createdAt"), JsonConverter(typeof(DateTimeConverter))]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt"), JsonConverter(typeof(DateTimeConverter))]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("workspace")]
    public string? Workspace { get; set; }
    
    [JsonProperty("tags")]
    public List<TagAppliedDto> Tags { get; set; }
    
    [JsonProperty("folder")]
    public ProgramFolderEntity Folder { get; set; }
}