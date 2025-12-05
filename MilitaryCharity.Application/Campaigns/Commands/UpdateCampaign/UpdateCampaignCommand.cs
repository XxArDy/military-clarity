using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Commands.UpdateCampaign;

public sealed record UpdateCampaignCommand(
    Guid CampaignId,
    string Title,
    string Description,
    decimal TargetAmount,
    string Currency,
    DateTimeOffset? EndsAt,
    string? CoverImageUrl,
    string? CardNumber,
    IReadOnlyList<RafflePrizeData>? Raffles) : IRequest<Result>;

public sealed record RafflePrizeData(
    Guid? Id,
    string PrizeName,
    string? Description,
    decimal MinimumAmount,
    string? ImageUrl);

