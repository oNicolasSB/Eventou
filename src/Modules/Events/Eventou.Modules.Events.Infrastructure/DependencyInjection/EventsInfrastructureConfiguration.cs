using Eventou.Modules.Events.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Eventou.Modules.Events.Infrastructure.DependencyInjection;

public static class EventsInfrastructureConfiguration
{
    public static IServiceCollection AddEventsInfrastructure(this IServiceCollection services)
    {
        services.AddEventsApplication();

        return services;
    }
}
