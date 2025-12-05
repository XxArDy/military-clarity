namespace MilitaryCharity.Domain.Events;

public abstract record DomainEventBase : IDomainEvent
{
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}

