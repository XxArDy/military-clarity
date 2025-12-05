using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Commands.BlockUser;

public sealed class BlockUserCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<BlockUserCommand, Result>
{
    public async Task<Result> Handle(BlockUserCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Result.Failure("Тільки адміністратор може блокувати користувачів.");
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure("Користувач не знайдено.");
        }

        user.Block();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

