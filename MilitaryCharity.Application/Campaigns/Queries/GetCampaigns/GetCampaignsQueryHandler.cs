using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Campaigns.Dtos;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Campaigns.Queries.GetCampaigns;

public sealed class GetCampaignsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetCampaignsQuery, IReadOnlyList<CampaignListItemDto>>
{
    public async Task<IReadOnlyList<CampaignListItemDto>> Handle(GetCampaignsQuery request, CancellationToken cancellationToken)
    {
        var campaigns = await dbContext.Campaigns
            .AsNoTracking()
            .Include(c => c.RafflePrizes)
            .ToListAsync(cancellationToken);

        var campaignIds = campaigns.Select(c => c.Id).ToList();
        var donationCounts = await dbContext.Donations
            .Where(d => campaignIds.Contains(d.CampaignId))
            .GroupBy(d => d.CampaignId)
            .Select(g => new { CampaignId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CampaignId, x => x.Count, cancellationToken);

        return campaigns.Select(c => new CampaignListItemDto(
            c.Id,
            c.Title,
            c.Description,
            c.TargetAmount,
            c.CurrentAmount,
            c.Currency,
            c.Status.ToString(),
            c.CoverImageUrl,
            c.RafflePrizes.Any() ? c.RafflePrizes.Min(r => r.MinimumDonationAmount) : (decimal?)null,
            c.RafflePrizes.Any()
                ? new RafflePrizeDto(
                    c.RafflePrizes.Count > 1 
                        ? $"{c.RafflePrizes.Count} розіграшів" 
                        : c.RafflePrizes.First().PrizeName, 
                    c.RafflePrizes.First().Description,
                    c.RafflePrizes.Min(r => r.MinimumDonationAmount),
                    c.RafflePrizes.First().ImageUrl)
                : null,
            c.CreatorId,
            donationCounts.GetValueOrDefault(c.Id, 0)))
            .ToList();
    }
}

