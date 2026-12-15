using Apps.Marketo.Dtos.Email;
using Apps.Marketo.Models.Entities.Email;
using Apps.Marketo.Models.Identifiers;
using Newtonsoft.Json;

namespace Tests.Marketo;

[TestClass]
public class CreateEmailTests
{
    [TestMethod]
    public void DestinationSerializesFolderAndProgramIdentifiers()
    {
        Assert.AreEqual("{\"id\":123,\"type\":\"Program\"}",
            new MarketingFolderIdentifier { FolderId = "123_Program" }.ToFolderJson());
        Assert.AreEqual("{\"id\":456,\"type\":\"Folder\"}",
            new MarketingFolderIdentifier { FolderId = "456_Folder" }.ToFolderJson());
    }

    [TestMethod]
    public void EmailResponseMapsMissingAndNullOptionalFields()
    {
        var entity = JsonConvert.DeserializeObject<EmailEntity>(
            "{\"id\":123,\"name\":\"New email\",\"fromEmail\":null,\"subject\":null,\"ccFields\":null}")!;

        var result = new EmailDto(entity);

        Assert.AreEqual("123", result.Id);
        Assert.AreEqual("New email", result.Name);
        Assert.IsNull(result.FolderId);
        Assert.IsNull(result.SenderEmail);
        Assert.IsNull(result.Subject);
        Assert.AreEqual(0, result.CCFields.Count);
    }
}
