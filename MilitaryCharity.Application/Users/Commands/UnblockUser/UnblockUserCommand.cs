using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Users.Commands.UnblockUser;

public sealed record UnblockUserCommand(Guid UserId) : IRequest<Result>;

