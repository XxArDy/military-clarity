namespace MilitaryCharity.Application.Common.Interfaces;

public interface INotificationPublisher
{
    Task PublishCampaignProgressAsync(Guid campaignId, decimal currentAmount, decimal targetAmount, CancellationToken cancellationToken = default);
    Task PublishWinnerAsync(Guid userId, Guid campaignId, string prizeName, CancellationToken cancellationToken = default);
    Task PublishDonationReceivedAsync(Guid recipientId, Guid campaignId, string donorName, decimal amount, decimal currentAmount, decimal targetAmount, CancellationToken cancellationToken = default);
}

