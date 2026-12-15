using Apps.Marketo.Dtos;
using Apps.Marketo.Invocables;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.DataSourceHandlers.FolderDataHandlers;

public class FormFolderDataHandler(InvocationContext invocationContext)
    : MarketoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken ct)
    {
        var folders = new List<FolderInfoDto>();
        const int pageSize = 200;
        for (var offset = 0; ; offset += pageSize)
        {
            var pageRequest = new RestRequest("/rest/asset/v1/folders.json", Method.Get)
                .AddQueryParameter("maxDepth", 10)
                .AddQueryParameter("maxReturn", pageSize)
                .AddQueryParameter("offset", offset);
            var page = (await Client.ExecuteWithErrorHandling<FolderInfoDto>(pageRequest)).ToList();
            folders.AddRange(page);
            if (page.Count < pageSize) break;
        }
        return SelectDestinations(folders, context.SearchString);
    }

    internal static IEnumerable<DataSourceItem> SelectDestinations(IEnumerable<FolderInfoDto> folders, string? search)
    {
        var all = folders.ToList();
        var programPaths = all.Where(x => string.Equals(x.FolderId?.Type, "Program", StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Path?.TrimEnd('/')).Where(x => !string.IsNullOrEmpty(x)).ToList();
        return all.Where(x => x.FolderId != null &&
                (string.Equals(x.FolderId.Type, "Program", StringComparison.OrdinalIgnoreCase) ||
                 (string.Equals(x.FolderId.Type, "Folder", StringComparison.OrdinalIgnoreCase) &&
                  (string.Equals(x.FolderType, "Form", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(x.FolderType, "Landing Page Form", StringComparison.OrdinalIgnoreCase) ||
                   (string.Equals(x.FolderType, "Marketing Folder", StringComparison.OrdinalIgnoreCase) &&
                    x.Path != null && programPaths.Any(path => x.Path.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase)))))))
            .Where(x => search == null || x.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(x => (x.Id, x.FolderId.Type.ToLowerInvariant()))
            .Select(x =>
            {
                var type = string.Equals(x.FolderId.Type, "Program", StringComparison.OrdinalIgnoreCase) ? "Program" : "Folder";
                return new DataSourceItem($"{x.Id}_{type}", $"{x.Name} ({type})");
            }).ToList();
    }
}
