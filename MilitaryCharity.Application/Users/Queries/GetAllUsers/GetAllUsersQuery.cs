using MediatR;
using MilitaryCharity.Application.Users.Dtos;

namespace MilitaryCharity.Application.Users.Queries.GetAllUsers;

public sealed record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;

