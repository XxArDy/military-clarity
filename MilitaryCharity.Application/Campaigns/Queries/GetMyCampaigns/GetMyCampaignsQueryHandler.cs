using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Application.Campaigns.Queries.GetMyCampaigns;

public sealed class GetMyCampaignsQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetMyCampaignsQuery, IReadOnlyList<CampaignDto>>
{
    public async Task<IReadOnlyList<CampaignDto>> Handle(GetMyCampaignsQuery request, CancellationToken cancellationToken)
    {
        var campaigns = await dbContext.Campaigns
            .AsNoTracking()
            .Include(c => c.RafflePrizes)
            .Where(c => c.CreatorId == request.UserId)
            .Select(c => new CampaignDto(
                c.Id,
                c.Title,
                c.Description,
                c.TargetAmount,
                c.CurrentAmount,
                c.Currency,
                c.Status.ToString(),
                c.CoverImageUrl,
                c.RafflePrizes.Any() ? c.RafflePrizes.Min(r => r.MinimumDonationAmount) : (decimal?)null,
                c.RafflePrizes.Any() && c.RafflePrizes.Count == 1
                    ? new RafflePrizeDto(
                        c.RafflePrizes.First().PrizeName,
                        c.RafflePrizes.First().Description,
                        c.RafflePrizes.First().MinimumDonationAmount,
                        c.RafflePrizes.First().ImageUrl)
                    : null,
                c.RafflePrizes.Select(rp => new RafflePrizeDto(
                    rp.PrizeName,
                    rp.Description,
                    rp.MinimumDonationAmount,
                    rp.ImageUrl)).ToList(),
                c.CreatorId,
                c.StartsAt,
                c.EndsAt))
            .ToListAsync(cancellationToken);

        return campaigns;
    }
}

