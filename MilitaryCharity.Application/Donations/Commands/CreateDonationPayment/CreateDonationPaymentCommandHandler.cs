using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Application.Payments.Interfaces;
using MilitaryCharity.Application.Payments.Models;
using System.Text.Json;

namespace MilitaryCharity.Application.Donations.Commands.CreateDonationPayment;

public sealed class CreateDonationPaymentCommandHandler(
    IApplicationDbContext dbContext,
    ILiqPayService liqPayService,
    ICurrentUserService currentUserService) : IRequestHandler<CreateDonationPaymentCommand, Result<LiqPayForm>>
{
    public async Task<Result<LiqPayForm>> Handle(CreateDonationPaymentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await dbContext.Campaigns
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CampaignId, cancellationToken);

            if (campaign is null)
            {
                return Result<LiqPayForm>.Failure("Збір не знайдено.");
            }

            if (campaign.Status is not (Domain.Enums.CampaignStatus.Active or Domain.Enums.CampaignStatus.Completed))
            {
                return Result<LiqPayForm>.Failure("Збір не приймає пожертви.");
            }

            var userId = currentUserService.GetUserId();

            var metadata = new
            {
                campaignId = request.CampaignId,
                userId = userId,
                isAnonymous = request.IsAnonymous
            };

            var metadataJson = JsonSerializer.Serialize(metadata);
            var truncatedDescription = campaign.Title.Length > 140 ? campaign.Title[..140] : campaign.Title;
            var paymentRequest = new LiqPayPaymentRequest(
                Guid.NewGuid(),
                request.Amount,
                request.Currency,
                truncatedDescription,
                metadataJson,
                null);

            var form = liqPayService.CreatePaymentForm(paymentRequest);
            return Result<LiqPayForm>.Success(form);
        }
        catch (Exception ex)
        {
            return Result<LiqPayForm>.Failure($"Помилка створення платежу: {ex.Message}");
        }
    }
}

