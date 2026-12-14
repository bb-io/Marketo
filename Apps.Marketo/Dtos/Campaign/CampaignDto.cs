using Apps.Marketo.Models.Entities.Campaigns;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Dtos.Campaign;

public class CampaignDto(CampaignEntity entity)
{
    [Display("Campaign ID")]
    public string Id { get; set; } = entity.Id;

    [Display("Campaign name")]
    public string Name { get; set; } = entity.Name;

    [Display("Campaign description")]
    public string Description { get; set; } = entity.Description;

    [Display("Campaign type")]
    public string Type { get; set; } = entity.Type;

    [Display("Campaign status")]
    public string Status { get; set; } = entity.Status;

    [Display("Campaign is system")]
    public bool IsSystem { get; set; } = entity.IsSystem;

    [Display("Campaign is active")]
    public bool IsActive { get; set; } = entity.IsActive;

    [Display("Campaign is requestable")]
    public bool IsRequestable { get; set; } = entity.IsRequestable;

    [Display("Qualification rule type")]
    public string QualificationRuleType { get; set; } = entity.QualificationRuleType;

    [Display("Qualification rule interval")]
    public int? QualificationRuleInterval { get; set; } = entity.QualificationRuleInterval;

    [Display("Qualification rule unit")]
    public string? QualificationRuleUnit { get; set; } = entity.QualificationRuleUnit;

    [Display("Campaign max members")]
    public int MaxMembers { get; set; } = entity.MaxMembers;

    [Display("Communication limit enabled")]
    public bool IsCommunicationLimitEnabled { get; set; } = entity.IsCommunicationLimitEnabled;

    [Display("Campaign smart list ID")]
    public string SmartListId { get; set; } = entity.SmartListId.ToString();

    [Display("Campaign flow ID")]
    public string FlowId { get; set; } = entity.FlowId.ToString();

    [Display("Parent program ID")]
    public string? ParentProgramId { get; set; } = entity.ParentProgramId?.ToString();

    [Display("Campaign created at")]
    public DateTime CreatedAt { get; set; } = entity.CreatedAt;

    [Display("Campaign updated at")]
    public DateTime UpdatedAt { get; set; } = entity.UpdatedAt;

    [Display("Campaign workspace")]
    public string Workspace { get; set; } = entity.Workspace;

    [Display("Campaign URL")]
    public string? ComputedUrl { get; set; } = entity.ComputedUrl;
}