using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(
    string RefreshTokenValue) : IRequest<Result<RefreshTokenResponse>>;

public sealed record RefreshTokenResponse(
    Guid UserId,
    string Email,
    string? DisplayName,
    string Role,
    string AccessToken,
    string RefreshToken);

