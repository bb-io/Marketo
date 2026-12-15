using Apps.Marketo.Invocables;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.DataSourceHandlers;

public class AvailableFormFieldsDataHandler(InvocationContext invocationContext)
    : MarketoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken ct)
    {
        var fields = await Client.ExecuteWithErrorHandling<AvailableFormField>(
            new RestRequest("/rest/asset/v1/form/fields.json", Method.Get));
        return (fields ?? []).Where(x => !string.IsNullOrEmpty(x.Id) &&
            (string.IsNullOrEmpty(context.SearchString) || x.Id.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase)
             || (x.DataType?.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase) ?? false)
             || (x.Label?.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase) ?? false)))
            .Select(x => new DataSourceItem(x.Id, $"{x.Id} ({x.DataType ?? "unknown"})"))
            .ToList();
    }

    public class AvailableFormField
    {
        public string Id { get; set; } = string.Empty;
        public string? DataType { get; set; }
        public string? Label { get; set; }
    }
}
