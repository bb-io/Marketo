using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Programs.Request;

public class SearchProgramsRequest
{
    [Display("Name patterns", Description = "Use '*' to represent wildcards in name")]
    public List<string>? NamePatterns { get; set; }
    
    [Display("Exclude programs matched by patterns")]
    public bool? ExcludeMatched { get; set; }
}