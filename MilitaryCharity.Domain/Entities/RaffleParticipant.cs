using MilitaryCharity.Domain.Common;

namespace MilitaryCharity.Domain.Entities;

public class RaffleParticipant : AuditableEntity
{
    public Guid CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public Guid DonationId { get; private set; }
    public Donation? Donation { get; private set; }

    public Guid? UserId { get; private set; }
    public User? User { get; private set; }

    public Guid RafflePrizeId { get; private set; }
    public RafflePrize? RafflePrize { get; private set; }

    public string TicketNumber { get; private set; } = string.Empty;
    public DateTimeOffset EnteredAt { get; private set; } = DateTimeOffset.UtcNow;
    public bool IsWinner { get; private set; }

    public void MarkAsWinner()
    {
        IsWinner = true;
    }

    public static RaffleParticipant Create(Guid campaignId, Guid donationId, Guid? userId, string ticketNumber, Guid rafflePrizeId)
    {
        return new RaffleParticipant
        {
            CampaignId = campaignId,
            DonationId = donationId,
            UserId = userId,
            TicketNumber = ticketNumber,
            RafflePrizeId = rafflePrizeId
        };
    }
}

