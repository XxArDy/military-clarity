using MilitaryCharity.Application.Auth.Commands.Login;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Tests.Helpers;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;
using Moq;
using Xunit;

namespace MilitaryCharity.Application.Tests.Auth;

public class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotFound()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var tokenServiceMock = new Mock<ITokenService>();

        var users = new List<User>().AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Users).Returns(users.Object);

        var handler = new LoginCommandHandler(
            dbContextMock.Object,
            passwordHasherMock.Object,
            tokenServiceMock.Object);

        var command = new LoginCommand("nonexistent@example.com", "password123");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Невірна пошта або пароль", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenPasswordIsIncorrect()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var tokenServiceMock = new Mock<ITokenService>();

        var user = User.Create(
            "test@example.com",
            "hashedpassword",
            UserRole.Donor,
            "Test User");

        var users = new List<User> { user }.AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Users).Returns(users.Object);
        passwordHasherMock.Setup(x => x.VerifyPassword("hashedpassword", "wrongpassword"))
            .Returns(false);

        var handler = new LoginCommandHandler(
            dbContextMock.Object,
            passwordHasherMock.Object,
            tokenServiceMock.Object);

        var command = new LoginCommand("test@example.com", "wrongpassword");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Невірна пошта або пароль", result.Error);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenPasswordHashIsNull()
    {
        // Arrange
        var dbContextMock = new Mock<IApplicationDbContext>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var tokenServiceMock = new Mock<ITokenService>();

        var user = User.Create(
            "test@example.com",
            null!,
            UserRole.Donor,
            "Test User");

        var users = new List<User> { user }.AsQueryable().BuildMockDbSet();
        dbContextMock.Setup(x => x.Users).Returns(users.Object);

        var handler = new LoginCommandHandler(
            dbContextMock.Object,
            passwordHasherMock.Object,
            tokenServiceMock.Object);

        var command = new LoginCommand("test@example.com", "password123");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Помилка автентифікації", result.Error);
    }
}

