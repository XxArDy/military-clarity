using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Commands.Logout;

public sealed class LogoutCommandHandler(
    IApplicationDbContext dbContext) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.RefreshTokenValue))
        {
            var tokenEntity = await dbContext.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshTokenValue && rt.UserId == request.UserId, cancellationToken);

            if (tokenEntity is not null)
            {
                tokenEntity.Revoke();
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        return Result.Success();
    }
}

