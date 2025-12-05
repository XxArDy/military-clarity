using System.Linq;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Enums;
using ApplicationNotificationPublisher = MilitaryCharity.Application.Common.Interfaces.INotificationPublisher;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;

public sealed class CloseCampaignCommandHandler(
    IApplicationDbContext dbContext,
    IRandomizer randomizer,
    ApplicationNotificationPublisher notificationPublisher) : IRequestHandler<CloseCampaignCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CloseCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await dbContext.Campaigns
            .Include(c => c.RafflePrizes)
            .Include(c => c.RaffleParticipants)
            .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result<Guid>.Failure("Кампанія не знайдена.");
        }


        if (!request.IsAdmin && campaign.CreatorId != request.UserId)
        {
            return Result<Guid>.Failure("Тільки творець кампанії або адмін може її закрити.");
        }

        if (!campaign.RafflePrizes.Any())
        {
            campaign.Close();
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result<Guid>.Success(Guid.Empty);
        }


        Guid? firstWinnerId = null;
        foreach (var raffle in campaign.RafflePrizes)
        {
            var participants = campaign.RaffleParticipants
                .Where(p => p.RafflePrizeId == raffle.Id && !p.IsWinner)
                .ToList();

            if (participants.Count == 0)
            {
                continue;
            }

            var winnerIndex = randomizer.Next(participants.Count);
            var winner = participants[winnerIndex];
            winner.MarkAsWinner();
            raffle.SetWinner(winner.Id);

            if (firstWinnerId == null)
            {
                firstWinnerId = winner.Id;
            }


            if (winner.UserId.HasValue)
            {
                await notificationPublisher.PublishWinnerAsync(
                    winner.UserId.Value,
                    campaign.Id,
                    raffle.PrizeName,
                    cancellationToken);
            }
        }

        campaign.Close();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(firstWinnerId ?? Guid.Empty);
    }
}

