using MilitaryCharity.Application.Auth.Commands.Register;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Tests.Helpers;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Auth;

public class RegisterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserAlreadyExists()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var tokenServiceMock = new Mock<ITokenService>();

        var existingUser = User.Create(
            "test@example.com",
            "hashedpassword",
            UserRole.Donor,
            "Test User");

        var users = new List<User> { existingUser }.AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Users).Returns(users.Object);

        var handler = new RegisterCommandHandler(
            dbContextMock.Object,
            passwordHasherMock.Object,
            tokenServiceMock.Object);

        var command = new RegisterCommand("test@example.com", "password123", "Test User", "Donor");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("вже існує", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenPasswordTooShort()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var tokenServiceMock = new Mock<ITokenService>();

        var users = new List<User>().AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Users).Returns(users.Object);

        var handler = new RegisterCommandHandler(
            dbContextMock.Object,
            passwordHasherMock.Object,
            tokenServiceMock.Object);

        var command = new RegisterCommand("test@example.com", "12345", "Test User", "Donor");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("мінімум 6 символів", result.Error);
    }
}

