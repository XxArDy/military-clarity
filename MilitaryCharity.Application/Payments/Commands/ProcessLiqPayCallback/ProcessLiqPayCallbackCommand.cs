using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Payments.Commands.ProcessLiqPayCallback;

public sealed record ProcessLiqPayCallbackCommand(string Data, string Signature) : IRequest<Result>;

