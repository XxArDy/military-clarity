using MediatR;
using MilitaryCharity.Application.Campaigns.Dtos;

namespace MilitaryCharity.Application.Campaigns.Queries.GetCampaigns;

public sealed record GetCampaignsQuery : IRequest<IReadOnlyList<CampaignListItemDto>>;

