using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Commands.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string? DisplayName,
    string? Role) : IRequest<Result<RegisterResponse>>;

public sealed record RegisterResponse(
    Guid UserId,
    string Email,
    string? DisplayName,
    string Role,
    string AccessToken,
    string RefreshToken);

