using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Campaigns.Commands.AddReport;

public sealed class AddCampaignReportCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<AddCampaignReportCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AddCampaignReportCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Result<Guid>.Failure("Користувач не авторизований.");
        }

        var campaign = await dbContext.Campaigns
            .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result<Guid>.Failure("Збір не знайдено.");
        }

        if (campaign.CreatorId != userId.Value)
        {
            return Result<Guid>.Failure("Ви не можете додавати звіти до цього збору.");
        }

        Withdrawal? withdrawal = null;
        if (request.WithdrawalId.HasValue)
        {
            withdrawal = await dbContext.Withdrawals
                .FirstOrDefaultAsync(w => w.Id == request.WithdrawalId.Value && w.CampaignId == request.CampaignId, cancellationToken);

            if (withdrawal is null)
            {
                return Result<Guid>.Failure("Виведення коштів не знайдено.");
            }
        }

        var isRequired = request.WithdrawalId.HasValue && withdrawal != null && !withdrawal.IsReported;

        var report = CampaignReport.Create(
            request.CampaignId,
            request.Title,
            request.Description,
            request.ImageUrl,
            request.WithdrawalId,
            isRequired);

        await dbContext.AddAsync(report, cancellationToken);

        // Якщо це обов'язковий звіт після виведення коштів, позначаємо виведення як звітене
        if (isRequired && withdrawal != null)
        {
            withdrawal.MarkAsReported();
            dbContext.Update(withdrawal);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(report.Id);
    }
}

