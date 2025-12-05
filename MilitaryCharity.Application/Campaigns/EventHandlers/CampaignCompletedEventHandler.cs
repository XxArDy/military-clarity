using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Events;
using ApplicationNotificationPublisher = MilitaryCharity.Application.Common.Interfaces.INotificationPublisher;

namespace MilitaryCharity.Application.Campaigns.EventHandlers;

public sealed class CampaignCompletedEventHandler(
    IApplicationDbContext dbContext,
    IRandomizer randomizer,
    ApplicationNotificationPublisher notificationPublisher) : IDomainEventHandler<CampaignCompletedEvent>
{
    public async Task Handle(CampaignCompletedEvent domainEvent, CancellationToken cancellationToken)
    {
        var campaign = await dbContext.Campaigns
            .Include(c => c.RafflePrizes)
            .Include(c => c.RaffleParticipants)
            .FirstOrDefaultAsync(c => c.Id == domainEvent.CampaignId, cancellationToken);

        if (campaign is null || !campaign.RafflePrizes.Any())
        {
            return; // Немає розіграшів, нічого робити
        }

        // Проводимо розіграш для кожного призу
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

            // Відправляємо сповіщення переможцю
            if (winner.UserId.HasValue)
            {
                await notificationPublisher.PublishWinnerAsync(
                    winner.UserId.Value,
                    campaign.Id,
                    raffle.PrizeName,
                    cancellationToken);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

