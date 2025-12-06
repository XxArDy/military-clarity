using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Campaigns.Commands.WithdrawFunds;

public sealed class WithdrawFundsCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<WithdrawFundsCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(WithdrawFundsCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Result<Guid>.Failure("Користувач не авторизований.");
        }

        var campaign = await dbContext.Campaigns
            .Include(c => c.Withdrawals)
            .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result<Guid>.Failure("Збір не знайдено.");
        }

        if (campaign.CreatorId != userId.Value)
        {
            return Result<Guid>.Failure("Ви не можете виводити кошти з цього збору.");
        }

        if (string.IsNullOrWhiteSpace(campaign.CardNumber))
        {
            return Result<Guid>.Failure("Картка не вказана. Оновіть збір та додайте картку.");
        }

        if (request.Amount <= 0)
        {
            return Result<Guid>.Failure("Сума має бути більше нуля.");
        }

        var totalWithdrawn = campaign.Withdrawals.Sum(w => w.Amount);
        var availableAmount = campaign.CurrentAmount - totalWithdrawn;

        if (request.Amount > availableAmount)
        {
            return Result<Guid>.Failure($"Недостатньо коштів. Доступно: {availableAmount} {campaign.Currency}");
        }

        var withdrawal = Withdrawal.Create(
            campaign.Id,
            request.Amount,
            campaign.Currency,
            campaign.CardNumber);

        await dbContext.AddAsync(withdrawal, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(withdrawal.Id);
    }
}

