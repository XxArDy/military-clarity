using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Commands.VerifyUser;

public sealed record VerifyUserCommand(Guid UserId) : IRequest<Result>;

