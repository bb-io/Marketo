using Apps.Marketo.Dtos.Program;
using Apps.Marketo.Extensions;
using Apps.Marketo.Helper.FileFolder;
using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Entities.Programs;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Identifiers.Optional;
using Apps.Marketo.Models.Programs.Request;
using Apps.Marketo.Models.Programs.Response;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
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
        var program = await FetchProgram(programIdentifier.ProgramId);
        return new(program);
    }

    [Action("Create program", Description = "Create a new program")]
    public async Task<ProgramDto> CreateProgram(
        [ActionParameter] ChannelIdentifier channelIdentifier,
        [ActionParameter] CreateProgramRequest input,
        [ActionParameter] ProgramFolderIdentifier folderIdentifier)
    {
        var request = new RestRequest("/rest/asset/v1/programs.json", Method.Post)
            .AddParameter("name", input.Name)
            .AddParameter("type", input.Type)
            .AddParameter("channel", channelIdentifier.ChannelName)
            .AddParameter("folder", FileFolderHelper.ToFolderJson(folderIdentifier.FolderId));

        var response = await Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
        return new(response);
    }

    [Action("Clone program", Description = "Clone an existing program")]
    public async Task<ProgramDto> CloneProgram(
        [ActionParameter] ProgramIdentifier programIdentifier,
        [ActionParameter] CloneProgramRequest input,
        [ActionParameter] ProgramFolderIdentifier folderIdentifier)
    {
        var request = new RestRequest($"/rest/asset/v1/program/{programIdentifier.ProgramId}/clone.json", Method.Post)
            .AddParameter("name", input.Name)
            .AddParameter("folder", FileFolderHelper.ToFolderJson(folderIdentifier.FolderId));
        
        var response = await Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
        return new(response);
    }

    [Action("Update program", Description = "Update an existing program's metadata")]
    public async Task<ProgramDto> UpdateProgram(
        [ActionParameter] ProgramIdentifier programIdentifier,
        [ActionParameter] OptionalChannelIdentifier channelIdentifier,
        [ActionParameter] UpdateProgramRequest input)
    {
        var request = new RestRequest($"/rest/asset/v1/program/{programIdentifier.ProgramId}.json", Method.Post)
            .AddParameterIfNotNull("channel", channelIdentifier.ChannelName)
            .AddParameterIfNotNull("description", input.Description)
            .AddParameterIfNotNull("name", input.Name)
            .AddParameterIfNotNull("startDate", input.StartDate)
            .AddParameterIfNotNull("endDate", input.EndDate);
        
        if (request.Parameters.Count == 0)
            throw new PluginMisconfigurationException("Nothing to update. Please specify at least one field");

        var response = await Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
        return new(response);
    }

    [Action("Approve program", Description = "Approve a program. Only valid for unapproved email programs")]
    public async Task ApproveProgram([ActionParameter] ProgramIdentifier programIdentifier)
    {
        string programId = programIdentifier.ProgramId;
        
        var program = await FetchProgram(programId);
        if (program.Type != "Email")
            throw new PluginMisconfigurationException($"Can't approve program {programId} because it's not an email program");
        
        var request = new RestRequest($"/rest/asset/v1/program/{programId}/approve.json", Method.Post);
        await Client.ExecuteWithErrorHandling(request);
    }

    private Task<ProgramEntity> FetchProgram(string programId)
    {
        var request = new RestRequest($"/rest/asset/v1/program/{programId}.json");
        return Client.ExecuteWithErrorHandlingFirst<ProgramEntity>(request);
    }
}