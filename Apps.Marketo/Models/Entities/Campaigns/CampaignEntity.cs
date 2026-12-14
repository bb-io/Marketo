using Newtonsoft.Json;

namespace Apps.Marketo.Models.Entities.Campaigns;

public class CampaignEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("isSystem")]
    public bool IsSystem { get; set; }

    [JsonProperty("isActive")]
    public bool IsActive { get; set; }

    [JsonProperty("isRequestable")]
    public bool IsRequestable { get; set; }

    [JsonProperty("qualificationRuleType")]
    public string QualificationRuleType { get; set; } = string.Empty;

    [JsonProperty("qualificationRuleInterval")]
    public int? QualificationRuleInterval { get; set; }

    [JsonProperty("qualificationRuleUnit")]
    public string? QualificationRuleUnit { get; set; }

    [JsonProperty("maxMembers")]
    public int MaxMembers { get; set; }

    [JsonProperty("isCommunicationLimitEnabled")]
    public bool IsCommunicationLimitEnabled { get; set; }

    [JsonProperty("smartListId")]
    public int SmartListId { get; set; }

    [JsonProperty("flowId")]
    public int FlowId { get; set; }

    [JsonProperty("parentProgramId")]
    public int? ParentProgramId { get; set; }

    [JsonProperty("createdAt"), JsonConverter(typeof(DateTimeConverter))]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt"), JsonConverter(typeof(DateTimeConverter))]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("workspace")]
    public string Workspace { get; set; } = string.Empty;

    [JsonProperty("computedUrl")]
    public string? ComputedUrl { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;
}