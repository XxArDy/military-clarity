using MilitaryCharity.Domain.Common;

namespace MilitaryCharity.Domain.Entities;

public class Withdrawal : AuditableEntity
{
    public Guid CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "UAH";
    public string CardNumber { get; private set; } = string.Empty; // Маскується при відображенні
    public DateTimeOffset WithdrawnAt { get; private set; } = DateTimeOffset.UtcNow;
    public bool IsReported { get; private set; } // Чи є обов'язковий звіт

    public ICollection<CampaignReport> Reports { get; private set; } = new List<CampaignReport>();

    public static Withdrawal Create(
        Guid campaignId,
        decimal amount,
        string currency,
        string cardNumber)
    {
        return new Withdrawal
        {
            CampaignId = campaignId,
            Amount = amount,
            Currency = currency,
            CardNumber = cardNumber
        };
    }

    public void MarkAsReported()
    {
        IsReported = true;
    }
}

