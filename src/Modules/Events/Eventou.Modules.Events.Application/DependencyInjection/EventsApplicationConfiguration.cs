using Microsoft.Extensions.DependencyInjection;

namespace Eventou.Modules.Events.Application.DependencyInjection;

public static class EventsApplicationConfiguration
{
    public static IServiceCollection AddEventsApplication(this IServiceCollection services)
    {
        // Register application services, e.g., command handlers, query handlers, etc.
        // services.AddScoped<IEventService, EventService>();

        return services;
    }
}
