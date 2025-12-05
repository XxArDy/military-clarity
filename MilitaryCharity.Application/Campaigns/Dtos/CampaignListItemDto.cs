namespace MilitaryCharity.Application.Campaigns.Dtos;

public sealed record CampaignListItemDto(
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
    Guid? CreatorId,
    int DonationCount);

