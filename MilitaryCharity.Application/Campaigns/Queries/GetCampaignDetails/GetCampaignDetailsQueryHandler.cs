using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Campaigns.Dtos;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Queries.GetCampaignDetails;

public sealed class GetCampaignDetailsQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetCampaignDetailsQuery, Result<CampaignDetailsDto>>
{
    public async Task<Result<CampaignDetailsDto>> Handle(GetCampaignDetailsQuery request, CancellationToken cancellationToken)
    {
        var campaign = await dbContext.Campaigns
            .AsNoTracking()
            .Include(c => c.RafflePrizes)
            .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result<CampaignDetailsDto>.Failure("Campaign not found.");
        }

        var donationCount = await dbContext.Donations
            .CountAsync(d => d.CampaignId == request.CampaignId, cancellationToken);

        var totalWithdrawn = await dbContext.Withdrawals
            .Where(w => w.CampaignId == request.CampaignId)
            .SumAsync(w => w.Amount, cancellationToken);

        return Result<CampaignDetailsDto>.Success(CampaignDetailsDto.FromCampaign(campaign, donationCount, totalWithdrawn));
    }
}

