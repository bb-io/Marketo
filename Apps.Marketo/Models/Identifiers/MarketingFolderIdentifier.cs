using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Apps.Marketo.Helper.FileFolder;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers;

public class MarketingFolderIdentifier
{
    [Display("Folder ID"), DataSource(typeof(MarketingFolderDataHandler))]
    public string FolderId { get; set; } = string.Empty;
    
    public string ToFolderJson()
    {
        return FileFolderHelper.ToFolderJson(FolderId);
    }
}