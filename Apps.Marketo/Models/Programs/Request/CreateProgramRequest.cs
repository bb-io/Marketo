using Apps.Marketo.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Marketo.Models.Programs.Request;

public class CreateProgramRequest
{
    [Display("Program name")]
    public string Name { get; set; } = string.Empty;
    
    [Display("Program type"), StaticDataSource(typeof(ProgramTypeDataHandler))]
    public string Type { get; set; } = string.Empty;
}