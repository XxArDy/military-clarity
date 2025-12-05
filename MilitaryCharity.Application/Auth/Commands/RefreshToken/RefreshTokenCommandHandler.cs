using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Auth.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IApplicationDbContext dbContext,
    ITokenService tokenService) : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenEntity = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshTokenValue && !rt.IsRevoked, cancellationToken);

        if (tokenEntity is null || tokenEntity.ExpiresAt < DateTimeOffset.UtcNow)
        {
            return Result<RefreshTokenResponse>.Failure("Невірний або прострочений refresh token.");
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == tokenEntity.UserId, cancellationToken);

        if (user is null)
        {
            return Result<RefreshTokenResponse>.Failure("Користувач не знайдено.");
        }


        tokenEntity.Revoke();


        var newAccessToken = tokenService.GenerateAccessToken(user);
        var newRefreshTokenValue = tokenService.GenerateRefreshToken();
        var refreshExpirationDays = tokenService.GetRefreshTokenExpirationDays();
        var newRefreshTokenEntity = Domain.Entities.RefreshToken.Create(user.Id, newRefreshTokenValue, DateTimeOffset.UtcNow.AddDays(refreshExpirationDays));

        await dbContext.AddAsync(newRefreshTokenEntity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<RefreshTokenResponse>.Success(new RefreshTokenResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role.ToString(),
            newAccessToken,
            newRefreshTokenValue));
    }
}

