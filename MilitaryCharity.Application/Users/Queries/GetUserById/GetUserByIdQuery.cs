using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDto>>;

public sealed record UserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string? PhoneNumber,
    string Role);

