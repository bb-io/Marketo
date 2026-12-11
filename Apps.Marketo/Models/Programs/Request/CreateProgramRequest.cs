using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Apps.Marketo.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Programs.Request;

public class CreateProgramRequest
{
    [Display("Program name")]
    public string Name { get; set; } = string.Empty;
    
    [Display("Program type"), StaticDataSource(typeof(ProgramTypeDataHandler))]
    public string Type { get; set; } = string.Empty;

    [Display("Folder ID"), DataSource(typeof(ProgramFolderDataHandler))]
    public string FolderId { get; set; } = string.Empty;
}