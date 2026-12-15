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
