using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Auth.Commands.Logout;

public sealed record LogoutCommand(
    Guid UserId,
    string? RefreshTokenValue) : IRequest<Result>;

