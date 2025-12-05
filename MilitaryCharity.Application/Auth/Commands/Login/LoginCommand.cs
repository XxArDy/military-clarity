using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Commands.Login;

public sealed record LoginCommand(
    string Email,
    string Password) : IRequest<Result<LoginResponse>>;

public sealed record LoginResponse(
    Guid UserId,
    string Email,
    string? DisplayName,
    string Role,
    string AccessToken,
    string RefreshToken);

