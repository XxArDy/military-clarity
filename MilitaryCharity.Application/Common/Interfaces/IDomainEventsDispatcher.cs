using MilitaryCharity.Domain.Events;

namespace MilitaryCharity.Application.Common.Interfaces;

public interface IDomainEventsDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}

