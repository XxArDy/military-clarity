namespace MilitaryCharity.Application.Payments.Models;

public sealed record LiqPayMetadata
{
    public Guid CampaignId { get; init; }
    public Guid? UserId { get; init; }
    public bool IsAnonymous { get; init; }
};

