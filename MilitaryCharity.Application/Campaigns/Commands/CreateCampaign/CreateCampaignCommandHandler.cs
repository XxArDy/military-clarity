using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Application.Campaigns.Commands.CreateCampaign;

public sealed class CreateCampaignCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<CreateCampaignCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == request.CreatorId, cancellationToken);

            if (user is null)
            {
                return Result<Guid>.Failure("Користувач не знайдено.");
            }

            var isAdmin = currentUserService.IsAdmin();
            var isCreator = user.Role == UserRole.Creator && user.IsVerified;

            if (!isAdmin && !isCreator)
            {
                return Result<Guid>.Failure("Тільки верифіковані організатори можуть створювати збори. Зверніться до адміністратора для отримання статусу Creator.");
            }

            var campaign = Campaign.Create(
                request.CreatorId,
                request.Title,
                request.Description,
                request.TargetAmount,
                request.Currency,
                request.EndsAt,
                null,
                request.CoverImageUrl,
                request.CardNumber);

            await dbContext.AddAsync(campaign, cancellationToken);

            if (request.Raffles != null && request.Raffles.Count > 0)
            {
                foreach (var raffleData in request.Raffles)
                {
                    var prize = RafflePrize.Create(
                        campaign.Id,
                        raffleData.PrizeName,
                        raffleData.MinimumAmount,
                        raffleData.Description,
                        raffleData.ImageUrl);

                    await dbContext.AddAsync(prize, cancellationToken);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(campaign.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Помилка створення збору: {ex.Message}");
        }
    }
}

