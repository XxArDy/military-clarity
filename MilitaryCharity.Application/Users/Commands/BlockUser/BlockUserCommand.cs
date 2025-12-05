using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Commands.BlockUser;

public sealed record BlockUserCommand(Guid UserId) : IRequest<Result>;

