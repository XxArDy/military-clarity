using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;

public sealed record CloseCampaignCommand(
    Guid CampaignId,
    Guid UserId,
    bool IsAdmin) : IRequest<Result<Guid>>;

