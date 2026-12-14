using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Marketo.DataSourceHandlers.FolderDataHandlers;

public class MarketingFolderDataHandler(InvocationContext invocationContext)
    : ContentFolderDataHandler(invocationContext, new() { ContentTypes = ["Marketing Folder"] });