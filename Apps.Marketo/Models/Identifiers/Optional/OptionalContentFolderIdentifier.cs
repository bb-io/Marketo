using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers.Optional;

public class OptionalContentFolderIdentifier
{
    [Display("Folder ID"), DataSource(typeof(ContentFolderDataHandler))]
    public string? FolderId { get; set; }
}