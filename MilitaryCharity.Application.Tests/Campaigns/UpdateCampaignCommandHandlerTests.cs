using MilitaryCharity.Application.Campaigns.Commands.UpdateCampaign;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Entities;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Campaigns;

public class UpdateCampaignCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotAuthorized()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var currentUserServiceMock = new Mock<ICurrentUserService>();
        
        currentUserServiceMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

        var handler = new UpdateCampaignCommandHandler(dbContextMock.Object, currentUserServiceMock.Object);

        var command = new UpdateCampaignCommand(
            Guid.NewGuid(),
            "Title",
            "Description",
            10000,
            "UAH",
            null,
            null,
            null,
            null);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("не авторизований", result.Error);
    }
}

