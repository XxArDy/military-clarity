using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MilitaryCharity.Api.Hubs;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Entities;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Api.Services;

public sealed class HubNotificationPublisher(
    IHubContext<NotificationHub> hubContext,
    IServiceScopeFactory serviceScopeFactory) : INotificationPublisher
{
    public async Task PublishCampaignProgressAsync(Guid campaignId, decimal currentAmount, decimal targetAmount, CancellationToken cancellationToken = default)
    {
        // Отримуємо кількість донатів
        int donationCount = 0;
        using (var scope = serviceScopeFactory.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
            donationCount = await dbContext.Donations
                .CountAsync(d => d.CampaignId == campaignId, cancellationToken);
        }

        var progressPercentage = targetAmount == 0 
            ? 0 
            : Math.Round(currentAmount / targetAmount * 100, 2);

        var payload = new
        {
            campaignId,
            currentAmount,
            targetAmount,
            donationCount,
            progressPercentage
        };

        await hubContext.Clients.Group(CampaignGroup(campaignId))
            .SendAsync("campaignProgressUpdated", payload, cancellationToken);
    }

    public async Task PublishWinnerAsync(Guid userId, Guid campaignId, string prizeName, CancellationToken cancellationToken = default)
    {
        Notification notification;
        using (var scope = serviceScopeFactory.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
            notification = Notification.Create(
                userId,
                NotificationType.System,
                "Вітаємо! Ви виграли приз!",
                $"Ви виграли {prizeName} у розіграші!",
                campaignId);

            await dbContext.AddAsync(notification, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var payload = new
        {
            id = notification.Id.ToString(),
            title = notification.Title,
            message = notification.Message,
            type = (int)notification.Type,
            isRead = notification.IsRead,
            createdAt = notification.CreatedAt,
            campaignId = notification.CampaignId?.ToString()
        };

        await hubContext.Clients.Group(UserGroup(userId))
            .SendAsync("newNotification", payload, cancellationToken);
    }

    public async Task PublishDonationReceivedAsync(Guid recipientId, Guid campaignId, string donorName, decimal amount, decimal currentAmount, decimal targetAmount, CancellationToken cancellationToken = default)
    {
        Notification notification;
        using (var scope = serviceScopeFactory.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
            notification = Notification.Create(
                recipientId,
                NotificationType.System,
                "Новий донат!",
                $"Отримано {amount} від {donorName}. Зібрано: {currentAmount}/{targetAmount}",
                campaignId);

            await dbContext.AddAsync(notification, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var payload = new
        {
            id = notification.Id.ToString(),
            title = notification.Title,
            message = notification.Message,
            type = (int)notification.Type,
            isRead = notification.IsRead,
            createdAt = notification.CreatedAt,
            campaignId = notification.CampaignId?.ToString()
        };

        await hubContext.Clients.Group(UserGroup(recipientId))
            .SendAsync("newNotification", payload, cancellationToken);
    }

    private static string CampaignGroup(Guid campaignId) => $"campaign-{campaignId}";
    private static string UserGroup(Guid userId) => $"user-{userId}";
}

