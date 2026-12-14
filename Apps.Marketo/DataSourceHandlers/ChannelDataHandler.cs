using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Entities.Channels;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.DataSourceHandlers;

public class ChannelDataHandler(InvocationContext invocationContext) : MarketoInvocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var request = new RestRequest("/rest/asset/v1/channels.json");
        var response = await Client.Paginate<ChannelEntity>(request, maxPages: 1);
        
        return response
            .ApplyContainsFilter(context.SearchString, x => x.Name)
            .Select(x => new DataSourceItem(x.Name, x.Name))
            .ToList();
    }
}