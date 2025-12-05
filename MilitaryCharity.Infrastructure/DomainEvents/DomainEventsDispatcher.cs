using System.Collections.Concurrent;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Events;
using Microsoft.Extensions.DependencyInjection;

namespace MilitaryCharity.Infrastructure.DomainEvents;

internal sealed class DomainEventsDispatcher(IServiceProvider serviceProvider) : IDomainEventsDispatcher
{
    private static readonly ConcurrentDictionary<Type, Type> HandlerTypeCache = new();
    private static readonly ConcurrentDictionary<Type, Type> WrapperTypeCache = new();

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            using var scope = serviceProvider.CreateScope();

            var domainEventType = domainEvent.GetType();
            var handlerType = HandlerTypeCache.GetOrAdd(domainEventType, type => typeof(IDomainEventHandler<>).MakeGenericType(type));

            var handlers = scope.ServiceProvider.GetServices(handlerType);

            foreach (var handler in handlers)
            {
                if (handler is null)
                {
                    continue;
                }

                var wrapper = HandlerWrapper.Create(handler, domainEventType);
                await wrapper.Handle(domainEvent, cancellationToken);
            }
        }
    }

    private abstract class HandlerWrapper
    {
        public abstract Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken);

        public static HandlerWrapper Create(object handler, Type domainEventType)
        {
            var wrapperType = WrapperTypeCache.GetOrAdd(domainEventType, type => typeof(HandlerWrapper<>).MakeGenericType(type));
            return (HandlerWrapper)Activator.CreateInstance(wrapperType, handler)!;
        }
    }

    private sealed class HandlerWrapper<TDomainEvent>(object handler) : HandlerWrapper
        where TDomainEvent : IDomainEvent
    {
        private readonly IDomainEventHandler<TDomainEvent> _handler = (IDomainEventHandler<TDomainEvent>)handler;

        public override Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken)
        {
            return _handler.Handle((TDomainEvent)domainEvent, cancellationToken);
        }
    }
}

