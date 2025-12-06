using MilitaryCharity.Application.Campaigns.Queries.GetCampaigns;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Tests.Helpers;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Campaigns;

public class GetCampaignsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoCampaignsExist()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();

        var campaigns = new List<Campaign>().AsQueryable().BuildMockDbSet();
        var donations = new List<Donation>().AsQueryable().BuildMockDbSet();

        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        dbContextMock.Setup(x => x.Donations).Returns(donations.Object);

        var handler = new GetCampaignsQueryHandler(dbContextMock.Object);
        var query = new GetCampaignsQuery();

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ShouldReturnCampaigns_WhenCampaignsExist()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var userId = Guid.NewGuid();
        var campaignId = Guid.NewGuid();

        var campaign = Campaign.Create(
            userId,
            "Test Campaign",
            "Description",
            10000,
            "UAH",
            DateTimeOffset.UtcNow.AddDays(30));

        var idProperty = typeof(Campaign).BaseType!.GetProperty("Id", 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        idProperty?.SetValue(campaign, campaignId);

        var campaigns = new List<Campaign> { campaign }.AsQueryable().BuildMockDbSet();
        var donations = new List<Donation>().AsQueryable().BuildMockDbSet();

        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        dbContextMock.Setup(x => x.Donations).Returns(donations.Object);

        var handler = new GetCampaignsQueryHandler(dbContextMock.Object);
        var query = new GetCampaignsQuery();

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(campaignId, result[0].Id);
        Assert.Equal("Test Campaign", result[0].Title);
    }
}

