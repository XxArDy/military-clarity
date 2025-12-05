using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Application.Payments.Interfaces;
using MilitaryCharity.Domain.Entities;
using ApplicationNotificationPublisher = MilitaryCharity.Application.Common.Interfaces.INotificationPublisher;

namespace MilitaryCharity.Application.Payments.Commands.ProcessLiqPayCallback;

public sealed class ProcessLiqPayCallbackCommandHandler(
    ILiqPayService liqPayService,
    IApplicationDbContext dbContext,
    ApplicationNotificationPublisher notificationPublisher,
    ILogger<ProcessLiqPayCallbackCommandHandler> logger) : IRequestHandler<ProcessLiqPayCallbackCommand, Result>
{
    private static readonly HashSet<string> SuccessStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "success", 
        "sandbox", 
        "sandbox_success"
    };

    public async Task<Result> Handle(ProcessLiqPayCallbackCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing LiqPay callback. Data length: {DataLength}", request.Data?.Length ?? 0);

        if (string.IsNullOrWhiteSpace(request.Data) || string.IsNullOrWhiteSpace(request.Signature))
        {
            logger.LogWarning("Missing LiqPay data or signature");
            return Result.Failure("Missing LiqPay data or signature.");
        }

        if (!liqPayService.ValidateSignature(request.Data, request.Signature))
        {
            logger.LogWarning("Invalid LiqPay signature");
            return Result.Failure("Invalid LiqPay signature.");
        }

        var payload = liqPayService.DecodePayload(request.Data);
        logger.LogInformation("Payload decoded. Status: {Status}, OrderId: {OrderId}, Amount: {Amount}", 
            payload.Status, payload.OrderId, payload.Amount);

        var metadata = liqPayService.DecodeMetadata(payload.Info);

        if (metadata is null)
        {
            logger.LogWarning("Missing LiqPay metadata");
            return Result.Failure("Missing LiqPay metadata.");
        }

        logger.LogInformation("Metadata decoded. CampaignId: {CampaignId}, UserId: {UserId}, IsAnonymous: {IsAnonymous}", 
            metadata.CampaignId, metadata.UserId, metadata.IsAnonymous);

        if (!SuccessStatuses.Contains(payload.Status))
        {
            logger.LogInformation("Payment status is not success: {Status}. Skipping processing.", payload.Status);
            return Result.Success();
        }

        var campaign = await dbContext.Campaigns
            .Include(c => c.RafflePrizes)
            .FirstOrDefaultAsync(c => c.Id == metadata.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result.Failure("Campaign not found for callback.");
        }

        var paymentReference = payload.PaymentId ?? payload.OrderId;
        logger.LogInformation("Payment reference: {PaymentReference}", paymentReference);
        
        // Перевірка на дублікати платежів
        var existingDonation = await dbContext.Donations
            .FirstOrDefaultAsync(d => d.PaymentReference == paymentReference, cancellationToken);
        
        if (existingDonation is not null)
        {
            logger.LogInformation("Payment already processed. PaymentReference: {PaymentReference}", paymentReference);
            // Платіж вже оброблено, повертаємо успіх
            return Result.Success();
        }

        logger.LogInformation("Creating donation. CampaignId: {CampaignId}, Amount: {Amount}, PaymentReference: {PaymentReference}", 
            campaign.Id, payload.Amount, paymentReference);

        var donation = Donation.Create(
            campaign.Id,
            payload.Amount,
            payload.Currency,
            metadata.IsAnonymous,
            paymentReference,
            metadata.UserId);

        await dbContext.AddAsync(donation, cancellationToken);

        campaign.UpdateProgress(payload.Amount);
        dbContext.Update(campaign);

        logger.LogInformation("Campaign progress updated. CurrentAmount: {CurrentAmount}, TargetAmount: {TargetAmount}", 
            campaign.CurrentAmount, campaign.TargetAmount);

        var eligibleRaffles = campaign.RafflePrizes
            .Where(r => payload.Amount >= r.MinimumDonationAmount)
            .ToList();

        logger.LogInformation("Eligible raffles: {Count}", eligibleRaffles.Count);

        foreach (var raffle in eligibleRaffles)
        {
            var ticket = $"T-{payload.OrderId}-{raffle.Id}";
            var participant = RaffleParticipant.Create(campaign.Id, donation.Id, metadata.UserId, ticket, raffle.Id);
            await dbContext.AddAsync(participant, cancellationToken);
        }

        var savedChanges = await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Saved {Count} changes to database", savedChanges);
        
        await notificationPublisher.PublishCampaignProgressAsync(campaign.Id, campaign.CurrentAmount, campaign.TargetAmount, cancellationToken);
        
        // Notify campaign creator
        var donorName = metadata.IsAnonymous ? "Анонім" : "Благодійник"; // We could fetch user name if needed, but metadata has limited info. 
        // Ideally metadata should have donor name if provided.
        // Let's check if we can get donor name from User entity if userId is present.
        
        if (metadata.UserId.HasValue)
        {
             var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == metadata.UserId.Value, cancellationToken);
             if (user != null)
             {
                 donorName = user.DisplayName ?? "Благодійник";
             }
        }

        await notificationPublisher.PublishDonationReceivedAsync(
            campaign.CreatorId, 
            campaign.Id, 
            donorName, 
            payload.Amount, 
            campaign.CurrentAmount, 
            campaign.TargetAmount, 
            cancellationToken);

        return Result.Success();
    }
}

