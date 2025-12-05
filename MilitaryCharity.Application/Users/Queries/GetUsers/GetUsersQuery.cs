using MediatR;

namespace MilitaryCharity.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery : IRequest<IReadOnlyList<UserDto>>;

public sealed record UserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string Role);

