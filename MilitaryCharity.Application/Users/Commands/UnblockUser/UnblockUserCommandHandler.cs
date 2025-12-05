using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Commands.UnblockUser;

public sealed class UnblockUserCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<UnblockUserCommand, Result>
{
    public async Task<Result> Handle(UnblockUserCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Result.Failure("Тільки адміністратор може розблокувати користувачів.");
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure("Користувач не знайдено.");
        }

        user.Unblock();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

