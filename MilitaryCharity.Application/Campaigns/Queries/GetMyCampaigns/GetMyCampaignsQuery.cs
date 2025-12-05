using MediatR;

namespace MilitaryCharity.Application.Campaigns.Queries.GetMyCampaigns;

public sealed record GetMyCampaignsQuery(Guid UserId) : IRequest<IReadOnlyList<CampaignDto>>;

public sealed record CampaignDto(
    Guid Id,
    string Title,
    string Description,
    decimal TargetAmount,
    decimal CurrentAmount,
    string Currency,
    string Status,
    string? CoverImageUrl,
    decimal? MinimumRaffleAmount,
    RafflePrizeDto? RafflePrize,
    IReadOnlyList<RafflePrizeDto>? RafflePrizes,
    Guid? CreatorId,
    DateTimeOffset? StartsAt,
    DateTimeOffset? EndsAt);

public sealed record RafflePrizeDto(
    string Name,
    string? Description,
    decimal MinimumAmount,
    string? ImageUrl);

