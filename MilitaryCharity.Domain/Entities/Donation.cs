using MilitaryCharity.Domain.Common;

namespace MilitaryCharity.Domain.Entities;

public class Donation : AuditableEntity
{
    public Guid CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public Guid? UserId { get; private set; }
    public User? User { get; private set; }

    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "UAH";
    public bool IsAnonymous { get; private set; }

    public string PaymentProvider { get; private set; } = "LiqPay";
    public string PaymentReference { get; private set; } = string.Empty;
    public DateTimeOffset PaidAt { get; private set; } = DateTimeOffset.UtcNow;

    public RaffleParticipant? RaffleParticipant { get; private set; }

    public static Donation Create(
        Guid campaignId,
        decimal amount,
        string currency,
        bool isAnonymous,
        string paymentReference,
        Guid? userId = null)
    {
        return new Donation
        {
            CampaignId = campaignId,
            Amount = amount,
            Currency = currency,
            IsAnonymous = isAnonymous,
            PaymentReference = paymentReference,
            UserId = userId
        };
    }
}

