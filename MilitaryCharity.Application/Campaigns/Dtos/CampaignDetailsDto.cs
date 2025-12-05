using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Application.Campaigns.Dtos;

public sealed record CampaignDetailsDto(
    Guid Id,
    string Title,
    string Description,
    decimal TargetAmount,
    decimal CurrentAmount,
    decimal ProgressPercentage,
    CampaignStatus Status,
    string Currency,
    string? CoverImageUrl,
    IReadOnlyList<RafflePrizeDto> RafflePrizes,
    int DonationCount,
    decimal TotalWithdrawn,
    Guid CreatorId)
{
    public static CampaignDetailsDto FromCampaign(Campaign campaign, int donationCount, decimal totalWithdrawn = 0)
    {
        var progress = campaign.TargetAmount == 0
            ? 0
            : Math.Round(campaign.CurrentAmount / campaign.TargetAmount * 100, 2);

        var rafflePrizes = campaign.RafflePrizes
            .Select(r => new RafflePrizeDto(r.PrizeName, r.Description, r.MinimumDonationAmount, r.ImageUrl))
            .ToList();

        return new CampaignDetailsDto(
            campaign.Id,
            campaign.Title,
            campaign.Description,
            campaign.TargetAmount,
            campaign.CurrentAmount,
            progress,
            campaign.Status,
            campaign.Currency,
            campaign.CoverImageUrl,
            rafflePrizes,
            donationCount,
            totalWithdrawn,
            campaign.CreatorId);
    }
}

