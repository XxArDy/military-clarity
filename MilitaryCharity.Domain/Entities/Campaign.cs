using MilitaryCharity.Domain.Common;
using MilitaryCharity.Domain.Enums;
using MilitaryCharity.Domain.Events;

namespace MilitaryCharity.Domain.Entities;

public class Campaign : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal TargetAmount { get; private set; }
    public decimal CurrentAmount { get; private set; }
    public string Currency { get; private set; } = "UAH";
    public string? CoverImageUrl { get; private set; }
    public DateTimeOffset StartsAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndsAt { get; private set; }
    public CampaignStatus Status { get; private set; } = CampaignStatus.Draft;
    public decimal? MinimumRaffleAmount { get; private set; }
    public string? CardNumber { get; private set; } // Картка для виведення коштів

    public Guid CreatorId { get; private set; }

    public ICollection<RafflePrize> RafflePrizes { get; private set; } = new List<RafflePrize>();
    public ICollection<Donation> Donations { get; private set; } = new List<Donation>();
    public ICollection<RaffleParticipant> RaffleParticipants { get; private set; } = new List<RaffleParticipant>();
    public ICollection<Withdrawal> Withdrawals { get; private set; } = new List<Withdrawal>();
    public ICollection<CampaignReport> Reports { get; private set; } = new List<CampaignReport>();

    public static Campaign Create(
        Guid creatorId,
        string title,
        string description,
        decimal targetAmount,
        string currency,
        DateTimeOffset? endsAt,
        decimal? minimumRaffleAmount = null,
        string? coverImageUrl = null,
        string? cardNumber = null)
    {
        return new Campaign
        {
            CreatorId = creatorId,
            Title = title,
            Description = description,
            TargetAmount = Math.Max(targetAmount, 0),
            Currency = currency,
            EndsAt = endsAt,
            MinimumRaffleAmount = minimumRaffleAmount,
            CoverImageUrl = coverImageUrl,
            CardNumber = cardNumber,
            Status = CampaignStatus.Active
        };
    }

    public void UpdateCoverImage(string? url)
    {
        CoverImageUrl = url;
    }

    public void UpdateProgress(decimal amount)
    {
        var previousStatus = Status;
        CurrentAmount = Math.Max(0, CurrentAmount + amount);
        if (CurrentAmount >= TargetAmount && Status == CampaignStatus.Active)
        {
            Status = CampaignStatus.Completed;
            // Піднімаємо доменну подію для автоматичного розіграшу
            if (previousStatus == CampaignStatus.Active)
            {
                RaiseDomainEvent(new CampaignCompletedEvent(Id, CurrentAmount, TargetAmount));
            }
        }
    }

    public void Close()
    {
        Status = CampaignStatus.Closed;
    }

    public void UpdateCardNumber(string? cardNumber)
    {
        CardNumber = cardNumber;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        Title = title;
    }

    public void UpdateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));
        Description = description;
    }

    public void UpdateTargetAmount(decimal targetAmount)
    {
        if (targetAmount < 0)
            throw new ArgumentException("Target amount cannot be negative", nameof(targetAmount));
        TargetAmount = targetAmount;
    }

    public void UpdateCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));
        Currency = currency;
    }

    public void UpdateEndsAt(DateTimeOffset? endsAt)
    {
        EndsAt = endsAt;
    }
}

