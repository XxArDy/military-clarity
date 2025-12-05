using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Users.Dtos;

namespace MilitaryCharity.Application.Users.Queries.GetAllUsers;

public sealed class GetAllUsersQueryHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Array.Empty<UserDto>();
        }

        var users = await dbContext.Users
            .AsNoTracking()
            .Select(u => new UserDto(
                u.Id,
                u.Email,
                u.DisplayName,
                u.Role.ToString(),
                u.IsVerified,
                u.CreatedAt))
            .ToListAsync(cancellationToken);

        return users;
    }
}

