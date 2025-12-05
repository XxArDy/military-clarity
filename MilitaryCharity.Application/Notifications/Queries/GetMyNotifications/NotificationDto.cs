using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Application.Notifications.Queries.GetMyNotifications;

public record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    NotificationType Type,
    bool IsRead,
    DateTimeOffset CreatedAt,
    Guid? CampaignId
);
