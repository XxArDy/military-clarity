using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<Result<CurrentUserDto>>;

public sealed record CurrentUserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string? PhoneNumber,
    string Role);

