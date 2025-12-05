using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Campaigns.Dtos;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Application.Common.Mappings;

namespace MilitaryCharity.Application.Campaigns.Queries.GetAllCampaigns;

public sealed record GetAllCampaignsQuery(int Page, int PageSize) : IRequest<PaginatedList<CampaignListItemDto>>;

public sealed class GetAllCampaignsQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetAllCampaignsQuery, PaginatedList<CampaignListItemDto>>
{
    public async Task<PaginatedList<CampaignListItemDto>> Handle(GetAllCampaignsQuery request, CancellationToken cancellationToken)
    {
        var campaigns = await dbContext.Campaigns
            .AsNoTracking()
            .Include(c => c.RafflePrizes)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        var totalCount = campaigns.Count;
        var pageSize = request.PageSize;
        var pageNumber = request.Page;
        var totalPages = totalCount == 0 ? 1 : Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

        var paginatedCampaigns = campaigns
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var campaignIds = paginatedCampaigns.Select(c => c.Id).ToList();
        var donationCounts = await dbContext.Donations
            .Where(d => campaignIds.Contains(d.CampaignId))
            .GroupBy(d => d.CampaignId)
            .Select(g => new { CampaignId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CampaignId, x => x.Count, cancellationToken);

        var items = paginatedCampaigns.Select(c => new CampaignListItemDto(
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
            donationCounts.GetValueOrDefault(c.Id, 0))).ToList();

        return new PaginatedList<CampaignListItemDto>(items, totalCount, pageNumber, totalPages);
    }
}

