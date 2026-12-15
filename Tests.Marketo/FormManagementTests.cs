using Apps.Marketo.Actions;
using Apps.Marketo.DataSourceHandlers.FolderDataHandlers;
using Apps.Marketo.Dtos;
using Apps.Marketo.Dtos.Form;
using Apps.Marketo.Models.Entities;
using Apps.Marketo.Models.Entities.Form;
using Apps.Marketo.Models.Forms.Requests;
using Apps.Marketo.Models.Identifiers;
using Newtonsoft.Json;

namespace Tests.Marketo;

[TestClass]
public class FormManagementTests
{
    [TestMethod]
    public void AddFieldRequestPreservesDefaultsAndExplicitValues()
    {
        var form = new FormIdentifier { FormId = "123" };
        var request = FormActions.BuildAddFieldRequest(form, new AddFormFieldRequest { FieldId = "Company" });
        Assert.AreEqual("/rest/asset/v1/form/123/fields.json", request.Resource);
        Assert.AreEqual(1, request.Parameters.Count);
        Assert.AreEqual("Company", request.Parameters.Single().Value);

        request = FormActions.BuildAddFieldRequest(form, new AddFormFieldRequest
        {
            FieldId = "CustomField", Label = "Custom", Required = false, FormPrefill = false,
            MinValue = 0, MaxLength = 0, HintText = "Hint", ValidationMessage = "Invalid",
            Values = new[] { new SelectLabelValue { Label = "One", Value = "1", IsDefault = false, Selected = true } }
        });
        Assert.AreEqual("false", request.Parameters.Single(x => x.Name == "required").Value);
        Assert.AreEqual("false", request.Parameters.Single(x => x.Name == "formPrefill").Value);
        Assert.AreEqual("0", request.Parameters.Single(x => x.Name == "minValue").Value);
        Assert.AreEqual("0", request.Parameters.Single(x => x.Name == "maxLength").Value);
        Assert.AreEqual("[{\"label\":\"One\",\"value\":\"1\",\"isDefault\":false,\"selected\":true}]", request.Parameters.Single(x => x.Name == "values").Value);
    }

    [TestMethod]
    public void AddedFieldResponseMapsFieldIdAndChoices()
    {
        var field = JsonConvert.DeserializeObject<FormFieldDto>("{\"id\":\"Company\",\"label\":\"Company\",\"fieldMetaData\":{\"values\":[{\"label\":\"One\",\"value\":\"1\"}]}}")!;
        var response = new Apps.Marketo.Models.Forms.Responses.AddFormFieldResponse("123", field);
        Assert.AreEqual("123", response.FormId);
        Assert.AreEqual("Company", response.FieldId);
        Assert.AreEqual("1", response.Values!.Single().Value);
    }
    [TestMethod]
    public void CreateRequestPreservesDefaultsAndSerializesOptionalValues()
    {
        var folder = new FormFolderIdentifier { FolderId = "456_Program" };
        var request = FormActions.BuildCreateFormRequest(new() { Name = "Test" }, folder);
        Assert.AreEqual(2, request.Parameters.Count);
        Assert.AreEqual("{\"id\":456,\"type\":\"Program\"}", request.Parameters.Single(x => x.Name == "folder").Value);
        request = FormActions.BuildCreateFormRequest(new CreateFormRequest
        {
            Name = "Test", Description = "Description", Language = "French", Locale = "fr_FR",
            Theme = "simple", LabelPosition = "left", FontFamily = "Helvetica", FontSize = "13px",
            ProgressiveProfiling = false
        }, folder);
        Assert.AreEqual(10, request.Parameters.Count);
        Assert.AreEqual("false", request.Parameters.Single(x => x.Name == "progressiveProfiling").Value);
    }

    [TestMethod]
    public void FormMappingAcceptsSparseResponses()
    {
        var entity = JsonConvert.DeserializeObject<FormEntity>("{\"id\":123,\"name\":\"Test\",\"folder\":null,\"knownVisitor\":null}")!;
        var result = new FormDto(entity);
        Assert.AreEqual("123", result.Id);
        Assert.IsNull(result.FolderId);
        Assert.IsNull(result.KnownVisitorTemplate);
    }

    [TestMethod]
    public void SelectorIncludesFormFoldersProgramsAndTheirFolders()
    {
        FolderInfoDto Folder(string id, string type, string folderType, string path) => new()
        { Id = id, Name = id, FolderId = new AssetFolder { Type = type }, FolderType = folderType, Path = path };
        var folders = new[] {
            Folder("1", "Folder", "Landing Page Form", "/Design Studio/Forms"),
            Folder("2", "Program", "Program", "/Marketing Activities/Program"),
            Folder("3", "Folder", "Marketing Folder", "/Marketing Activities/Program/Assets"),
            Folder("4", "Folder", "Marketing Folder", "/Marketing Activities/Other"),
            Folder("5", "Folder", "Email", "/Design Studio/Emails") };
        var ids = FormFolderDataHandler.SelectDestinations(folders, null).Select(x => x.Value).ToList();
        CollectionAssert.AreEquivalent(new[] { "1_Folder", "2_Program", "3_Folder" }, ids);
    }
}
