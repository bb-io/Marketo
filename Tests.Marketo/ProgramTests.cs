using Apps.Marketo.Actions;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Programs.Request;
using Tests.Marketo.Base;

namespace Tests.Marketo;

[TestClass]
public class ProgramTests : TestBase
{
    private ProgramActions Actions => new(InvocationContext);
        
    [TestMethod]
    public async Task SearchPrograms_ReturnsPrograms()
    {
        // Arrange
        var input = new SearchProgramsRequest { NamePatterns = ["*Recursive*"] };

        // Act
        var result = await Actions.SearchPrograms(input);

        // Assert
        PrintJsonResult(result.Programs);
    }

    [TestMethod]
    public async Task GetProgram_ReturnsProgram()
    {
        // Arrange
        var programIdentifier = new ProgramIdentifier { ProgramId = "1013" };

        // Act
        var result = await Actions.GetProgram(programIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task CreateProgram_ReturnsCreatedProgram()
    {
        // Arrange
        var channelIdentifier = new ChannelIdentifier { ChannelName = "Webinar" };
        var input = new CreateProgramRequest
        {
            Name = "program from tests2",
            Type = "Event",
            FolderId = "82_Folder"
        };

        // Act
        var result = await Actions.CreateProgram(channelIdentifier, input);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }
}