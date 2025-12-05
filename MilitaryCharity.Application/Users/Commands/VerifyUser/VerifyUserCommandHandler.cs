using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Application.Users.Commands.VerifyUser;

public sealed class VerifyUserCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<VerifyUserCommand, Result>
{
    public async Task<Result> Handle(VerifyUserCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Result.Failure("Тільки адміністратор може верифікувати користувачів.");
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure("Користувач не знайдено.");
        }

        user.PromoteToCreator();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

