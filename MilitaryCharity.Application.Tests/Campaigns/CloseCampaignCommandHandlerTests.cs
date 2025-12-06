using MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Tests.Helpers;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Campaigns;

public class CloseCampaignCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenCampaignNotFound()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var randomizerMock = new Mock<IRandomizer>();
        var notificationPublisherMock = new Mock<INotificationPublisher>();

        var campaigns = new List<Campaign>().AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);

        var handler = new CloseCampaignCommandHandler(
            dbContextMock.Object,
            randomizerMock.Object,
            notificationPublisherMock.Object);

        var command = new CloseCampaignCommand(Guid.NewGuid(), Guid.NewGuid(), false);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("не знайдена", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserIsNotCreator()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var randomizerMock = new Mock<IRandomizer>();
        var notificationPublisherMock = new Mock<INotificationPublisher>();

        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var campaignId = Guid.NewGuid();

        var campaign = Campaign.Create(
            otherUserId,
            "Test Campaign",
            "Description",
            10000,
            "UAH",
            DateTimeOffset.UtcNow.AddDays(30));

        var idProperty = typeof(Campaign).BaseType!.GetProperty("Id", 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        idProperty?.SetValue(campaign, campaignId);

        var campaigns = new List<Campaign> { campaign }.AsQueryable().BuildMockDbSet();
        var raffleParticipants = new List<RaffleParticipant>().AsQueryable().BuildMockDbSet();

        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        dbContextMock.Setup(x => x.RaffleParticipants).Returns(raffleParticipants.Object);

        var handler = new CloseCampaignCommandHandler(
            dbContextMock.Object,
            randomizerMock.Object,
            notificationPublisherMock.Object);

        var command = new CloseCampaignCommand(campaignId, userId, false);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Тільки творець кампанії", result.Error);
    }
}

