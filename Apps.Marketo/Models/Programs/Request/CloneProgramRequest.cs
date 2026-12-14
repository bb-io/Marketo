using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Programs.Request;

public class CloneProgramRequest
{
    [Display("Program name")]
    public string Name { get; set; } = string.Empty;
}