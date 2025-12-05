using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
{
    public async Task<Result<CurrentUserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .Select(u => new CurrentUserDto(
                u.Id,
                u.Email,
                u.DisplayName,
                u.PhoneNumber,
                u.Role.ToString()))
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result<CurrentUserDto>.Failure("Користувач не знайдено.");
        }

        return Result<CurrentUserDto>.Success(user);
    }
}

