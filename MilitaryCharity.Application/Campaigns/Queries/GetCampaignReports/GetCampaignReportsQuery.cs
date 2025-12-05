using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Application.Campaigns.Queries.GetCampaignReports;

public sealed record GetCampaignReportsQuery(Guid CampaignId) : IRequest<List<CampaignReportDto>>;

public sealed record CampaignReportDto(
    Guid Id,
    string Title,
    string Description,
    string? ImageUrl,
    DateTimeOffset CreatedAt,
    bool IsRequired,
    Guid? WithdrawalId);

public sealed class GetCampaignReportsQueryHandler(
    IApplicationDbContext dbContext) : IRequestHandler<GetCampaignReportsQuery, List<CampaignReportDto>>
{
    public async Task<List<CampaignReportDto>> Handle(GetCampaignReportsQuery request, CancellationToken cancellationToken)
    {
        return await dbContext.CampaignReports
            .Where(r => r.CampaignId == request.CampaignId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new CampaignReportDto(
                r.Id,
                r.Title,
                r.Description,
                r.ImageUrl,
                r.CreatedAt,
                r.IsRequired,
                r.WithdrawalId))
            .ToListAsync(cancellationToken);
    }
}

