using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

            if (user is null)
            {
                return Result<LoginResponse>.Failure("Невірна пошта або пароль.");
            }

            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                return Result<LoginResponse>.Failure("Помилка автентифікації. Зверніться до адміністратора.");
            }

            if (!passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
            {
                return Result<LoginResponse>.Failure("Невірна пошта або пароль.");
            }

            var accessToken = tokenService.GenerateAccessToken(user);
            var refreshTokenValue = tokenService.GenerateRefreshToken();
            var refreshExpirationDays = tokenService.GetRefreshTokenExpirationDays();
            var refreshTokenEntity = Domain.Entities.RefreshToken.Create(user.Id, refreshTokenValue, DateTimeOffset.UtcNow.AddDays(refreshExpirationDays));

            await dbContext.AddAsync(refreshTokenEntity, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<LoginResponse>.Success(new LoginResponse(
                user.Id,
                user.Email,
                user.DisplayName,
                user.Role.ToString(),
                accessToken,
                refreshTokenValue));
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.Failure($"Помилка входу: {ex.Message}");
        }
    }
}

