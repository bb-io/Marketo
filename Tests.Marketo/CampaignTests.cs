using Apps.Marketo.Actions;
using Apps.Marketo.Models.Campaigns.Request;
using Apps.Marketo.Models.Identifiers;
using Apps.Marketo.Models.Identifiers.Optional;
using Tests.Marketo.Base;

namespace Tests.Marketo;

[TestClass]
public class CampaignTests : TestBase
{
    private CampaignActions Actions => new(InvocationContext);
    
    [TestMethod]
    public async Task SearchCampaigns_ReturnsCampaigns()
    {
        // Arrange
        var input = new SearchCampaignsRequest { NamePatterns = ["Maintain*"] };

        // Act
        var result = await Actions.SearchCampaigns(input);

        // Assert
        PrintJsonResult(result.Campaigns);
    }
    
    [TestMethod]
    public async Task GetCampaign_ReturnsCampaign()
    {
        // Arrange
        var input = new CampaignIdentifier { CampaignId = "1023" };

        // Act
        var result = await Actions.GetCampaign(input);

        // Assert
        PrintJsonResult(result);
    }

    [TestMethod]
    public async Task CreateCampaign_ReturnsCreatedCampaign()
    {
        // Arrange
        string name = "created from tests";
        string description = "test description123";
        
        var folderId = new MarketingFolderIdentifier { FolderId = "45_Folder" };
        var input = new CreateCampaignRequest
        {
            Name = name,
            Description = description
        };

        // Act
        var result = await Actions.CreateCampaign(input, folderId);

        // Assert
        PrintJsonResult(result);
        
        Assert.AreEqual(name, result.Name);
        Assert.AreEqual(description, result.Description);
    }

    [TestMethod]
    public async Task CloneCampaign_ReturnsClonedCampaign()
    {
        // Arrange
        string name = "cloned from tests";
        string description = "cloned test description123";

        var campaignId = new CampaignIdentifier { CampaignId = "1035" };
        var folderId = new MarketingFolderIdentifier { FolderId = "45_Folder" };
        var input = new CreateCampaignRequest
        {
            Name = name,
            Description = description
        };

        // Act
        var result = await Actions.CloneCampaign(campaignId, input, folderId);

        // Assert
        PrintJsonResult(result);
        
        Assert.AreEqual(name, result.Name);
        Assert.AreEqual(description, result.Description);
    }

    [TestMethod]
    public async Task UpdateCampaign_ReturnsUpdatedCampaign()
    {
        // Arrange
        string name = "updated from tests";
        string description = "updated test description123";
        int maxMembers = 15;

        var campaignId = new CampaignIdentifier { CampaignId = "1035" };
        var folderId = new OptionalMarketingFolderIdentifier { FolderId = "48_Folder" };
        var input = new UpdateCampaignRequest
        {
            Name = name,
            Description = description,
            MaxMembers = maxMembers
        };

        // Act
        var result = await Actions.UpdateCampaign(campaignId, folderId, input);

        // Assert
        PrintJsonResult(result);
        
        Assert.AreEqual(name, result.Name);
        Assert.AreEqual(description, result.Description);
        Assert.AreEqual(maxMembers, result.MaxMembers);
    }

    [TestMethod]
    public async Task ActivateCampaign_IsSuccess()
    {
        // Arrange
        var campaignId = new CampaignIdentifier { CampaignId = "1035" };

        // Act
        await Actions.ActivateCampaign(campaignId);
    }
}