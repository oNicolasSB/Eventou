using Microsoft.AspNetCore.Builder;

namespace Eventou.Modules.Events.Presentation.DependencyInjection;

public static class EventsPresentationConfiguration
{
    public static IApplicationBuilder MapEventsEndpoints(this WebApplication app)
    {
        return app;
    }
}
