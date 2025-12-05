using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Commands.CreateCampaign;

public sealed record CreateCampaignCommand(
    Guid CreatorId,
    string Title,
    string Description,
    decimal TargetAmount,
    string Currency,
    DateTimeOffset? EndsAt,
    string? CoverImageUrl,
    string? CardNumber,
    IReadOnlyList<RafflePrizeData>? Raffles) : IRequest<Result<Guid>>;

public sealed record RafflePrizeData(
    string PrizeName,
    string? Description,
    decimal MinimumAmount,
    string? ImageUrl);

