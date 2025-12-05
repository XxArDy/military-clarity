using MilitaryCharity.Application.Campaigns.Commands.CreateCampaign;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Campaigns;

public class CreateCampaignCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistCampaignAndPrize_WhenRequestIsValid()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var storedEntities = new List<object>();

        dbContextMock
            .Setup(x => x.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()))
            .Callback<Campaign, CancellationToken>((entity, _) => storedEntities.Add(entity))
            .Returns(Task.CompletedTask);

        dbContextMock
            .Setup(x => x.AddAsync(It.IsAny<RafflePrize>(), It.IsAny<CancellationToken>()))
            .Callback<RafflePrize, CancellationToken>((entity, _) => storedEntities.Add(entity))
            .Returns(Task.CompletedTask);

        dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CreateCampaignCommandHandler(dbContextMock.Object);

        var raffles = new List<RafflePrizeData>
        {
            new RafflePrizeData("Signed Flag", "Unique memorabilia", 1000, null)
        };

        var command = new CreateCampaignCommand(
            Guid.NewGuid(),
            "Support Recon Unit",
            "Provide drones and optics",
            100000,
            "UAH",
            DateTimeOffset.UtcNow.AddDays(30),
            "https://cdn.example.com/image.jpg",
            null,
            raffles);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);

        var campaign = storedEntities.OfType<Campaign>().Single();
        Assert.Equal(command.Title, campaign.Title);
        Assert.Equal(CampaignStatus.Active, campaign.Status);

        var prize = storedEntities.OfType<RafflePrize>().Single();
        Assert.Equal(command.Raffles!.First().PrizeName, prize.PrizeName);

        dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

