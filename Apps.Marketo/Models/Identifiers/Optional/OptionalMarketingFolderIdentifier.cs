using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Apps.Marketo.Helper.FileFolder;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Identifiers.Optional;

public class OptionalMarketingFolderIdentifier
{
    [Display("Folder ID"), DataSource(typeof(MarketingFolderDataHandler))]
    public string? FolderId { get; set; }

    public string? ToFolderJson()
    {
        return string.IsNullOrEmpty(FolderId) ? null : FileFolderHelper.ToFolderJson(FolderId);
    }
}