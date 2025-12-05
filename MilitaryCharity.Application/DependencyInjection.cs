using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MilitaryCharity.Application.Common.Behaviors;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Events;

namespace MilitaryCharity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Реєструємо обробники доменних подій
        services.AddScoped<IDomainEventHandler<CampaignCompletedEvent>, Campaigns.EventHandlers.CampaignCompletedEventHandler>();

        return services;
    }
}

