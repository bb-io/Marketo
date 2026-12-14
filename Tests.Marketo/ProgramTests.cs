using Apps.Marketo.Actions;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Identifiers.Optional;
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
        var input = new SearchProgramsRequest { NamePatterns = [] };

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
        };
        var folderIdentifier = new MarketingFolderIdentifier { FolderId = "82_Folder" };

        // Act
        var result = await Actions.CreateProgram(channelIdentifier, input, folderIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task CloneProgram_ReturnsClonedProgram()
    {
        // Arrange
        var programIdentifier = new ProgramIdentifier { ProgramId = "1013" };
        var input = new CloneProgramRequest
        {
            Name = "program from tests cloned",
        };
        var folderIdentifier = new MarketingFolderIdentifier { FolderId = "92_Folder" };

        // Act
        var result = await Actions.CloneProgram(programIdentifier, input, folderIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task UpdateProgram_ReturnsUpdatedProgram()
    {
        // Arrange
        var programIdentifier = new ProgramIdentifier { ProgramId = "1013" };
        var channelIdentifier = new OptionalChannelIdentifier { ChannelName = "Tradeshow" };
        var input = new UpdateProgramRequest
        {
            Name = "program from tests updated",
            Description = "test123 desc hello world",
            EndDate = DateTime.UtcNow.AddDays(3)
        };

        // Act
        var result = await Actions.UpdateProgram(programIdentifier, channelIdentifier, input);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task ApproveProgram_IsSuccess()
    {
        // Arrange
        var programIdentifier = new ProgramIdentifier { ProgramId = "1012" };

        // Act
        await Actions.ApproveProgram(programIdentifier);
    }
}