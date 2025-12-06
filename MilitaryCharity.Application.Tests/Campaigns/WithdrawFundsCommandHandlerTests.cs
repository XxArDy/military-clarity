using MilitaryCharity.Application.Campaigns.Commands.WithdrawFunds;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Tests.Helpers;
using MilitaryCharity.Domain.Entities;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Campaigns;

public class WithdrawFundsCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotAuthorized()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();

        currentUserServiceMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

        var handler = new WithdrawFundsCommandHandler(
            dbContextMock.Object,
            currentUserServiceMock.Object);

        var command = new WithdrawFundsCommand(Guid.NewGuid(), 1000);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("не авторизований", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenCampaignNotFound()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();
        var userId = Guid.NewGuid();

        var campaigns = new List<Campaign>().AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(userId);

        var handler = new WithdrawFundsCommandHandler(
            dbContextMock.Object,
            currentUserServiceMock.Object);

        var command = new WithdrawFundsCommand(Guid.NewGuid(), 1000);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("не знайдено", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenAmountIsZero()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();
        var userId = Guid.NewGuid();
        var campaignId = Guid.NewGuid();

        var campaign = Campaign.Create(
            userId,
            "Test Campaign",
            "Description",
            10000,
            "UAH",
            DateTimeOffset.UtcNow.AddDays(30),
            null,
            null,
            "1234567890");

        var idProperty = typeof(Campaign).BaseType!.GetProperty("Id", 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        idProperty?.SetValue(campaign, campaignId);

        var campaigns = new List<Campaign> { campaign }.AsQueryable().BuildMockDbSet();
        var withdrawals = new List<Withdrawal>().AsQueryable().BuildMockDbSet();
        
        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        dbContextMock.Setup(x => x.Withdrawals).Returns(withdrawals.Object);
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(userId);

        var handler = new WithdrawFundsCommandHandler(
            dbContextMock.Object,
            currentUserServiceMock.Object);

        var command = new WithdrawFundsCommand(campaignId, 0);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("більше нуля", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenAmountExceedsCurrentAmount()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();
        var userId = Guid.NewGuid();
        var campaignId = Guid.NewGuid();

        var campaign = Campaign.Create(
            userId,
            "Test Campaign",
            "Description",
            10000,
            "UAH",
            DateTimeOffset.UtcNow.AddDays(30),
            null,
            null,
            "1234567890");

        var idProperty = typeof(Campaign).BaseType!.GetProperty("Id", 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        idProperty?.SetValue(campaign, campaignId);

        // Set current amount to 5000
        campaign.UpdateProgress(5000);

        var campaigns = new List<Campaign> { campaign }.AsQueryable().BuildMockDbSet();
        var withdrawals = new List<Withdrawal>().AsQueryable().BuildMockDbSet();
        
        dbContextMock.Setup(x => x.Campaigns).Returns(campaigns.Object);
        dbContextMock.Setup(x => x.Withdrawals).Returns(withdrawals.Object);
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns(userId);

        var handler = new WithdrawFundsCommandHandler(
            dbContextMock.Object,
            currentUserServiceMock.Object);

        var command = new WithdrawFundsCommand(campaignId, 10000); // More than current amount

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Недостатньо коштів", result.Error);
    }
}

