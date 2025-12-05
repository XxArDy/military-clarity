using MilitaryCharity.Domain.Common;

namespace MilitaryCharity.Domain.Entities;

public class RafflePrize : AuditableEntity
{
    public Guid CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public string PrizeName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public decimal MinimumDonationAmount { get; private set; }

    public Guid? WinnerParticipantId { get; private set; }
    public RaffleParticipant? WinnerParticipant { get; private set; }

    public static RafflePrize Create(Guid campaignId, string prizeName, decimal minimumDonationAmount, string? description = null, string? imageUrl = null)
    {
        return new RafflePrize
        {
            CampaignId = campaignId,
            PrizeName = prizeName,
            MinimumDonationAmount = minimumDonationAmount,
            Description = description,
            ImageUrl = imageUrl
        };
    }

    public void UpdateImage(string? url)
    {
        ImageUrl = url;
    }

    public void SetWinner(Guid participantId)
    {
        WinnerParticipantId = participantId;
    }

    public void Update(string prizeName, decimal minimumDonationAmount, string? description, string? imageUrl)
    {
        PrizeName = prizeName;
        MinimumDonationAmount = minimumDonationAmount;
        Description = description;
        ImageUrl = imageUrl;
    }
}

