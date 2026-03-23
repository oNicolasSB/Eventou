using Eventou.Modules.Events.Infrastructure.DependencyInjection;
using Eventou.Modules.Events.Presentation.DependencyInjection;

namespace Eventou.Api.Modules.Events;

public static class EventsModule
{
    public static IServiceCollection AddEventsModule(this IServiceCollection services)
    {
        services.AddEventsInfrastructure();

        return services;
    }

    public static IApplicationBuilder UseEventsModule(this WebApplication app)
    {
        app.MapEventsEndpoints();

        return app;
    }
}