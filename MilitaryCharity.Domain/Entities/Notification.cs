using MilitaryCharity.Domain.Common;
using MilitaryCharity.Domain.Enums;

namespace MilitaryCharity.Domain.Entities;

public class Notification : AuditableEntity
{
    public Guid UserId { get; private set; }
    public User? User { get; private set; }

    public Guid? CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public NotificationType Type { get; private set; } = NotificationType.System;
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }

    public static Notification Create(Guid userId, NotificationType type, string title, string message, Guid? campaignId = null)
    {
        return new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Message = message,
            CampaignId = campaignId
        };
    }

    public void MarkAsRead() => IsRead = true;
}

