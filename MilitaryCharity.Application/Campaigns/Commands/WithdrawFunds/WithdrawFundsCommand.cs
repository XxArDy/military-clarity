using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Commands.WithdrawFunds;

public sealed record WithdrawFundsCommand(
    Guid CampaignId,
    decimal Amount) : IRequest<Result<Guid>>;

