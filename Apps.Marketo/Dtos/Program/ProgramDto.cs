using Apps.Marketo.Models.Entities.Programs;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Dtos.Program;

public class ProgramDto(ProgramEntity entity)
{
    [Display("Program ID")]
    public string Id { get; set; } = entity.Id;

    [Display("Program name")]
    public string Name { get; set; } = entity.Name;

    [Display("Program channel")]
    public string Channel { get; set; } = entity.Channel;

    [Display("Program description")]
    public string? Description { get; set; } = entity.Description;

    [Display("Program status")]
    public string Status { get; set; } = entity.Status;

    [Display("Program type")]
    public string Type { get; set; } = entity.Type;

    [Display("Program created at")]
    public DateTime CreatedAt { get; set; } = entity.CreatedAt;

    [Display("Program updated at")]
    public DateTime? UpdatedAt { get; set; } = entity.UpdatedAt;

    [Display("Program workspace")]
    public string? Workspace { get; set; } = entity.Workspace;
}