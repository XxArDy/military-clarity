namespace MilitaryCharity.Domain.Events;

public sealed record CampaignCompletedEvent(
    Guid CampaignId,
    decimal CurrentAmount,
    decimal TargetAmount) : DomainEventBase;

