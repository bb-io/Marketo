using Apps.Marketo.Constants;
using Apps.Marketo.Dtos.Form;
using Apps.Marketo.Dtos;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Globalization;
using Apps.Marketo.Extensions;
using Apps.Marketo.Helper.FileFolder;
using Apps.Marketo.Helper.Filter;
using Apps.Marketo.Invocables;
using Apps.Marketo.Models.Content.Request;
using Apps.Marketo.Models.Entities.Form;
using Apps.Marketo.Models.Forms.Requests;
using Apps.Marketo.Models.Forms.Responses;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Identifiers.Optional;
using Apps.Marketo.Services.Content;
using Apps.Marketo.Services.Content.Models;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using RestSharp;

namespace Apps.Marketo.Actions;

[ActionList("Forms")]
public class FormActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : MarketoInvocable(invocationContext)
{
    private readonly ContentServiceFactory _factory = new(invocationContext, fileManagementClient);

    [Action("Add field to form", Description = "Add an existing Marketo field to a form and configure its display properties.")]
    public async Task<AddFormFieldResponse> AddFieldToForm([ActionParameter] FormIdentifier form, [ActionParameter] AddFormFieldRequest input)
    {
        var field = await Client.ExecuteWithErrorHandlingFirst<FormFieldDto>(BuildAddFieldRequest(form, input));
        return new AddFormFieldResponse(form.FormId, field);
    }

    internal static RestRequest BuildAddFieldRequest(FormIdentifier form, AddFormFieldRequest input)
    {
        var request = new RestRequest($"/rest/asset/v1/form/{form.FormId}/fields.json", Method.Post)
            .AddParameter("fieldId", input.FieldId)
            .AddParameterIfNotNull("label", input.Label)
            .AddParameterIfNotNull("dataType", input.DataType)
            .AddParameterIfNotNull("required", input.Required?.ToString().ToLowerInvariant())
            .AddParameterIfNotNull("hintText", input.HintText)
            .AddParameterIfNotNull("defaultValue", input.DefaultValue)
            .AddParameterIfNotNull("validationMessage", input.ValidationMessage)
            .AddParameterIfNotNull("maxLength", input.MaxLength?.ToString(CultureInfo.InvariantCulture))
            .AddParameterIfNotNull("fieldWidth", input.FieldWidth?.ToString(CultureInfo.InvariantCulture))
            .AddParameterIfNotNull("minValue", input.MinValue?.ToString(CultureInfo.InvariantCulture))
            .AddParameterIfNotNull("maxValue", input.MaxValue?.ToString(CultureInfo.InvariantCulture))
            .AddParameterIfNotNull("formPrefill", input.FormPrefill?.ToString().ToLowerInvariant());
        if (input.Values != null)
            request.AddParameter("values", JsonConvert.SerializeObject(input.Values, new JsonSerializerSettings
            { ContractResolver = new CamelCasePropertyNamesContractResolver(), NullValueHandling = NullValueHandling.Ignore }));
        return request;
    }

    [Action("Create form", Description = "Create a new form in a specified folder or program.")]
    public async Task<FormDto> CreateForm([ActionParameter] CreateFormRequest input,
        [ActionParameter] FormFolderIdentifier folder)
    {
        var request = BuildCreateFormRequest(input, folder);
        var result = await Client.ExecuteWithErrorHandlingFirst<FormEntity>(request);
        return new(result);
    }

    internal static RestRequest BuildCreateFormRequest(CreateFormRequest input, FormFolderIdentifier folder) =>
        new RestRequest("/rest/asset/v1/forms.json", Method.Post)
            .AddParameter("name", input.Name)
            .AddParameter("folder", folder.ToFolderJson())
            .AddParameterIfNotNull("description", input.Description)
            .AddParameterIfNotNull("language", input.Language)
            .AddParameterIfNotNull("locale", input.Locale)
            .AddParameterIfNotNull("theme", input.Theme)
            .AddParameterIfNotNull("labelPosition", input.LabelPosition)
            .AddParameterIfNotNull("fontFamily", input.FontFamily)
            .AddParameterIfNotNull("fontSize", input.FontSize)
            .AddParameterIfNotNull("progressiveProfiling", input.ProgressiveProfiling?.ToString().ToLowerInvariant());

    [Action("Clone form", Description = "Clone an existing form into a specified folder or program.")]
    public async Task<FormDto> CloneForm([ActionParameter] FormIdentifier source,
        [ActionParameter] CloneFormRequest input, [ActionParameter] FormFolderIdentifier folder)
    {
        var request = new RestRequest($"/rest/asset/v1/form/{source.FormId}/clone.json", Method.Post)
            .AddParameter("name", input.Name)
            .AddParameter("folder", folder.ToFolderJson())
            .AddParameterIfNotNull("description", input.Description);
        var result = await Client.ExecuteWithErrorHandlingFirst<FormEntity>(request);
        return new(result);
    }

    [Action("Approve form draft", Description = "Approve the current draft of a specific form.")]
    public async Task<FormDto> ApproveFormDraft([ActionParameter] FormIdentifier input)
    {
        var request = new RestRequest($"/rest/asset/v1/form/{input.FormId}/approveDraft.json", Method.Post);
        var result = await Client.ExecuteWithErrorHandlingFirst<FormEntity>(request);
        return new(result);
    }

    [Action("Get form", Description = "Get information of a specific form")]
    public async Task<FormDto> GetForm([ActionParameter] FormIdentifier input)
    {
        var endpoint = $"/rest/asset/v1/form/{input.FormId}.json";
        var request = new RestRequest(endpoint, Method.Get);
        var result = await Client.ExecuteWithErrorHandlingFirst<FormEntity>(request);
        return new(result);
    }

    [Action("Search forms", Description = "Search forms using specific criteria")]
    public async Task<SearchFormsResponse> ListRecentlyCreatedOrUpdatedForms([ActionParameter] SearchFormsRequest input)
    {
        input.Validate();

        var request = new RestRequest($"/rest/asset/v1/forms.json", Method.Get);
        await FileFolderHelper.AddFolderParameter(Client, request, input.FolderId);
        request.AddQueryParameterIfNotNull("status", input.Status);

        var forms = await Client.Paginate<FormEntity>(request);

        forms = forms
            .ApplyDateAfterFilter(input.CreatedAfter, x => x.CreatedAt)
            .ApplyDateBeforeFilter(input.CreatedBefore, x => x.CreatedAt)
            .ApplyDateAfterFilter(input.UpdatedAfter, x => x.UpdatedAt)
            .ApplyDateBeforeFilter(input.UpdatedBefore, x => x.UpdatedAt)
            .ApplyNamePatternFilter(input.NamePatterns, input.ExcludeMatched, x => x.Name);

        forms = await forms.ApplyIgnoreInArchiveFilter(Client, input.IgnoreInArchive, x => x.Folder);

        return new(forms.Select(x => new FormDto(x)).ToList());
    }

    [Action("Search forms fields", Description = "Search fields of a specific form")]
    public ListFormFieldsResponse ListFormsFields(
        [ActionParameter] GetMultipleFormsRequest getMultipleFormsRequest, 
        [ActionParameter] ListFormFieldsRequest listFormFields)
    {
        return new ListFormFieldsResponse() { FormFieldsIds = listFormFields.FormFields.Select(x => x.Split(' ').First()).ToList() };
    }

    [Action("Update form metadata", Description = "Update metadata of a specific form")]
    public async Task<FormDto> UpdateEmailMetadata(
        [ActionParameter] FormIdentifier input,
        [ActionParameter] UpdateFormMetadataRequest updateFormMetadata)
    {
        var request = new RestRequest($"/rest/asset/v1/form/{input.FormId}.json", Method.Post)
            .AddParameterIfNotNull("name", updateFormMetadata.Name)
            .AddParameterIfNotNull("description", updateFormMetadata.Description);

        var result = await Client.ExecuteWithErrorHandlingFirst<FormEntity>(request);
        return new(result);
    }

    [Action("Download form content", Description = "Download content of a specific form")]
    public async Task<DownloadFormResponse> GetFormAsHtml(
        [ActionParameter] FormIdentifier formInput,
        [ActionParameter] DownloadFormRequest downloadInput)
    {
        var service = _factory.GetContentService(ContentTypes.Form);
        var input = new DownloadContentRequest
        {
            ContentId = formInput.FormId,
            IgnoreFormFields = downloadInput.IgnoreFields,
            IgnoreVisibilityRules = downloadInput.IgnoreVisibilityRules,
        };

        var file = await service.DownloadContent(input);
        return new(file);
    }

    [Action("Upload form content", Description = "Upload content of a specific form")]
    public async Task UploadFormContent(
        [ActionParameter] OptionalFormIdenfitier formInput,
        [ActionParameter] UploadFormRequest uploadInput)
    {
        string html = await ContentDownloader.DownloadHtmlContent(fileManagementClient, uploadInput.File);
        var input = new UploadContentInput(html, formInput, uploadInput);

        var service = _factory.GetContentService(ContentTypes.Form);
        await service.UploadContent(input);
    }
}
