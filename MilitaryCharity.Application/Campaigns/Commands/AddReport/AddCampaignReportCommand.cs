using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Campaigns.Commands.AddReport;

public sealed record AddCampaignReportCommand(
    Guid CampaignId,
    string Title,
    string Description,
    string? ImageUrl,
    Guid? WithdrawalId = null) : IRequest<Result<Guid>>;

