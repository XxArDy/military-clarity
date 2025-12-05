using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .Select(u => new UserDto(
                u.Id,
                u.Email,
                u.DisplayName,
                u.Role.ToString()))
            .ToListAsync(cancellationToken);

        return users;
    }
}

