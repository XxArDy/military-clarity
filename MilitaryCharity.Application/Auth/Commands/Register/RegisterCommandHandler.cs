using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Application.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existingUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

            if (existingUser is not null)
            {
                return Result<RegisterResponse>.Failure("Користувач з цією поштою вже існує.");
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return Result<RegisterResponse>.Failure("Пароль має містити мінімум 6 символів.");
            }

            var passwordHash = passwordHasher.HashPassword(request.Password);

            var role = Enum.TryParse<UserRole>(request.Role ?? "Donor", true, out var parsedRole)
                ? parsedRole
                : UserRole.Donor;

            var user = Domain.Entities.User.Create(request.Email, passwordHash, role, request.DisplayName);

            await dbContext.AddAsync(user, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            var accessToken = tokenService.GenerateAccessToken(user);
            var refreshTokenValue = tokenService.GenerateRefreshToken();
            var refreshExpirationDays = tokenService.GetRefreshTokenExpirationDays();
            var refreshTokenEntity = Domain.Entities.RefreshToken.Create(user.Id, refreshTokenValue, DateTimeOffset.UtcNow.AddDays(refreshExpirationDays));

            await dbContext.AddAsync(refreshTokenEntity, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<RegisterResponse>.Success(new RegisterResponse(
                user.Id,
                user.Email,
                user.DisplayName,
                user.Role.ToString(),
                accessToken,
                refreshTokenValue));
        }
        catch (Exception ex)
        {
            return Result<RegisterResponse>.Failure($"Помилка реєстрації: {ex.Message}");
        }
    }
}

