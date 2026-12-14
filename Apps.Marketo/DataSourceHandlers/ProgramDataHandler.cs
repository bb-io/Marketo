using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Entities.Programs;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.DataSourceHandlers;

public class ProgramDataHandler(InvocationContext invocationContext) : MarketoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var request = new RestRequest("/rest/asset/v1/programs.json");
        var response = await Client.Paginate<ProgramEntity>(request, maxPages: 1);

        return response
            .ApplyContainsFilter(context.SearchString, x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Name))
            .ToList();
    }
}