using Apps.Marketo.Dtos.Program;
using Apps.Marketo.Helper.FileFolder;
using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Entities.Programs;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Programs.Request;
using Apps.Marketo.Models.Programs.Response;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Marketo.Actions;

[ActionList("Programs")]
public class ProgramActions(InvocationContext invocationContext) : MarketoInvocable(invocationContext)
{
    [Action("Search programs", Description = "Search programs using specific criteria")]
    public async Task<SearchProgramsResponse> SearchPrograms([ActionParameter] SearchProgramsRequest input)
    {
        var request = new RestRequest("/rest/asset/v1/programs.json");
        var response = await Client.Paginate<ProgramEntity>(request);

        var dtos = response
            .ApplyNamePatternFilter(input.NamePatterns, input.ExcludeMatched, x => x.Name)
            .Select(x => new ProgramDto(x)).ToList();
        
        return new(dtos);
    }

    [Action("Get program", Description = "Get information about a specific program")]
    public async Task<ProgramDto> GetProgram([ActionParameter] ProgramIdentifier programIdentifier)
    {
        var request = new RestRequest($"/rest/asset/v1/program/{programIdentifier.ProgramId}.json");
        var response = await Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
        return new(response);
    }

    [Action("Create program", Description = "Create a new program")]
    public async Task<ProgramDto> CreateProgram(
        [ActionParameter] ChannelIdentifier channelIdentifier,
        [ActionParameter] CreateProgramRequest input)
    {
        var request = new RestRequest("/rest/asset/v1/programs.json", Method.Post)
            .AddParameter("name", input.Name)
            .AddParameter("type", input.Type)
            .AddParameter("channel", channelIdentifier.ChannelName)
            .AddParameter("folder", FileFolderHelper.ToFolderJson(input.FolderId));

        var response = await Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
        return new(response);
    }
}