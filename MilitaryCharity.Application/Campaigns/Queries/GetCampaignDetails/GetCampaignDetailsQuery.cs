using MediatR;
using MilitaryCharity.Application.Campaigns.Dtos;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Queries.GetCampaignDetails;

public sealed record GetCampaignDetailsQuery(Guid CampaignId) : IRequest<Result<CampaignDetailsDto>>;

