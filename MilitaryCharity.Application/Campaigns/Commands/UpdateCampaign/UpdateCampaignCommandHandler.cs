using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Campaigns.Commands.UpdateCampaign;

public sealed class UpdateCampaignCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<UpdateCampaignCommand, Result>
{
    public async Task<Result> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Result.Failure("Користувач не авторизований.");
        }

        var campaign = await dbContext.Campaigns
            .Include(c => c.RafflePrizes)
            .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result.Failure("Збір не знайдено.");
        }

        if (campaign.CreatorId != userId.Value)
        {
            return Result.Failure("Ви не можете редагувати цей збір.");
        }

        // Оновлюємо основні поля
        campaign.UpdateTitle(request.Title);
        campaign.UpdateDescription(request.Description);
        campaign.UpdateTargetAmount(request.TargetAmount);
        campaign.UpdateCurrency(request.Currency);
        campaign.UpdateEndsAt(request.EndsAt);
        campaign.UpdateCoverImage(request.CoverImageUrl);
        campaign.UpdateCardNumber(request.CardNumber);

        // Оновлюємо розіграші
        if (request.Raffles is not null)
        {
            // 1. Оновлюємо існуючі та додаємо нові
            foreach (var raffleData in request.Raffles)
            {
                if (raffleData.Id.HasValue)
                {
                    // Спробуємо знайти існуючий розіграш
                    var existingRaffle = campaign.RafflePrizes
                        .FirstOrDefault(r => r.Id == raffleData.Id.Value);

                    if (existingRaffle != null)
                    {
                        existingRaffle.Update(
                            raffleData.PrizeName,
                            raffleData.MinimumAmount,
                            raffleData.Description,
                            raffleData.ImageUrl);
                    }
                }
                else
                {
                    // Це новий розіграш
                    var raffle = RafflePrize.Create(
                        campaign.Id,
                        raffleData.PrizeName,
                        raffleData.MinimumAmount,
                        raffleData.Description,
                        raffleData.ImageUrl);
                    await dbContext.AddAsync(raffle, cancellationToken);
                }
            }

            // 2. Видаляємо ті, яких немає в запиті (і які можна видалити)
            var requestRaffleIds = request.Raffles
                .Where(r => r.Id.HasValue)
                .Select(r => r.Id.Value)
                .ToList();

            var rafflesToRemove = campaign.RafflePrizes
                .Where(r => !requestRaffleIds.Contains(r.Id) && r.WinnerParticipantId == null)
                .ToList();

            foreach (var existingRaffle in rafflesToRemove)
            {
                 var hasParticipants = await dbContext.RaffleParticipants
                    .AnyAsync(p => p.RafflePrizeId == existingRaffle.Id, cancellationToken);
                
                if (!hasParticipants)
                {
                    dbContext.Remove(existingRaffle);
                }
            }
        }

        dbContext.Update(campaign);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

