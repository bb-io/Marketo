using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers;

public class ProgramFolderIdentifier
{
    [Display("Folder ID"), DataSource(typeof(ProgramFolderDataHandler))]
    public string FolderId { get; set; } = string.Empty;
}