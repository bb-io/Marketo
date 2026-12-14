using Apps.Marketo.Dtos.Campaign;
using Apps.Marketo.Extensions;
using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Campaigns.Request;
using Apps.Marketo.Models.Campaigns.Response;
using Apps.Marketo.Models.Entities.Campaigns;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Identifiers.Optional;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.Actions;

[ActionList("Campaigns")]
public class CampaignActions(InvocationContext invocationContext) : MarketoInvocable(invocationContext)
{
    [Action("Search campaigns", Description = "Search smart campaigns using specific criteria")]
    public async Task<SearchCampaignsResponse> SearchCampaigns([ActionParameter] SearchCampaignsRequest input)
    {
        var request = new RestRequest("/rest/asset/v1/smartCampaigns.json");
        var response = await Client.Paginate<CampaignEntity>(request);
        
        var dtos = response
            .ApplyNamePatternFilter(input.NamePatterns, input.ExcludeMatched, x => x.Name)
            .Select(x => new CampaignDto(x))
            .ToList();
        return new(dtos);
    }

    [Action("Get campaign", Description = "Get information about a specific smart campaign")]
    public async Task<CampaignDto> GetCampaign([ActionParameter] CampaignIdentifier campaignIdentifier)
    {
        var campaign = await FetchCampaign(campaignIdentifier.CampaignId);
        return new(campaign);
    }

    [Action("Create campaign", Description = "Create a new smart campaign")]
    public async Task<CampaignDto> CreateCampaign(
        [ActionParameter] CreateCampaignRequest input,
        [ActionParameter] MarketingFolderIdentifier folderIdentifier)
    {
        var request = new RestRequest("/rest/asset/v1/smartCampaigns.json", Method.Post)
            .AddParameterIfNotNull("description", input.Description)
            .AddParameter("name", input.Name)
            .AddParameter("folder", folderIdentifier.ToFolderJson());
        
        var response = await Client.ExecuteWithErrorHandlingFirst<CampaignEntity>(request);
        return new(response);
    }
    
    [Action("Clone campaign", Description = "Clone an existing smart campaign")]
    public async Task<CampaignDto> CloneCampaign(
        [ActionParameter] CampaignIdentifier campaignIdentifier,
        [ActionParameter] CreateCampaignRequest input,
        [ActionParameter] MarketingFolderIdentifier folderIdentifier)
    {
        var request = new RestRequest($"/rest/asset/v1/smartCampaign/{campaignIdentifier.CampaignId}/clone.json", Method.Post)
            .AddParameterIfNotNull("description", input.Description)
            .AddParameter("name", input.Name)
            .AddParameter("folder", folderIdentifier.ToFolderJson());
        
        var response = await Client.ExecuteWithErrorHandlingFirst<CampaignEntity>(request);
        return new(response);
    }

    [Action("Update campaign", Description = "Update an existing smart campaign's metadata")]
    public async Task<CampaignDto> UpdateCampaign(
        [ActionParameter] CampaignIdentifier campaignIdentifier,
        [ActionParameter] OptionalMarketingFolderIdentifier folderIdentifier,
        [ActionParameter] UpdateCampaignRequest input)
    {
        var request = new RestRequest($"/rest/asset/v1/smartCampaign/{campaignIdentifier.CampaignId}.json", Method.Post)
            .AddParameterIfNotNull("folder", folderIdentifier.ToFolderJson())
            .AddParameterIfNotNull("name", input.Name)
            .AddParameterIfNotNull("description", input.Description)
            .AddParameterIfNotNull("maxMembers", input.MaxMembers?.ToString())
            .EnsureHasParameters();
        
        var response = await Client.ExecuteWithErrorHandlingFirst<CampaignEntity>(request);
        return new(response);
    }

    [Action("Activate campaign", Description = "Activate a trigger smart campaign. Batch campaigns can't be activated")]
    public async Task ActivateCampaign([ActionParameter] CampaignIdentifier campaignIdentifier)
    {
        var campaign = await FetchCampaign(campaignIdentifier.CampaignId);
        if (campaign.Type != "trigger")
        {
            throw new PluginMisconfigurationException(
                $"Only trigger campaigns can be activated. Campaign {campaignIdentifier.CampaignId} is '{campaign.Type}'");
        }

        var request = new RestRequest($"/rest/asset/v1/smartCampaign/{campaignIdentifier.CampaignId}/activate.json", Method.Post);
        await Client.ExecuteWithErrorHandling(request);
    }

    private Task<CampaignEntity> FetchCampaign(string campaignId)
    {
        var request = new RestRequest($"/rest/asset/v1/smartCampaign/{campaignId}.json");
        return Client.ExecuteWithErrorHandlingFirst<CampaignEntity>(request);
    }
}