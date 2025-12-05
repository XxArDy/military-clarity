namespace MilitaryCharity.Application.Common.Interfaces;

public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : Domain.Events.IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
