using MilitaryCharity.Domain.Common;

namespace MilitaryCharity.Domain.Entities;

public class CampaignReport : AuditableEntity
{
    public Guid CampaignId { get; private set; }
    public Campaign? Campaign { get; private set; }

    public Guid? WithdrawalId { get; private set; }
    public Withdrawal? Withdrawal { get; private set; }

    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }
    public bool IsRequired { get; private set; } // Обов'язковий звіт після виведення коштів

    public static CampaignReport Create(
        Guid campaignId,
        string title,
        string description,
        string? imageUrl = null,
        Guid? withdrawalId = null,
        bool isRequired = false)
    {
        return new CampaignReport
        {
            CampaignId = campaignId,
            Title = title,
            Description = description,
            ImageUrl = imageUrl,
            WithdrawalId = withdrawalId,
            IsRequired = isRequired
        };
    }

    public void UpdateImage(string? url)
    {
        ImageUrl = url;
    }
}

