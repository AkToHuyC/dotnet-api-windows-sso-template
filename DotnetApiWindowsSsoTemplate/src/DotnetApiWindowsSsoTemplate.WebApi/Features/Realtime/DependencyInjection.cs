using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using System.Text.Json;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Realtime;
public static class DependencyInjection
{
    public static IServiceCollection AddRealtimeSync(this IServiceCollection services)
    {
        services.AddSignalR().AddJsonProtocol(options => options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
        services.AddScoped<ISyncEventPublisher, SignalRSyncEventPublisher>();
        return services;
    }
    public static WebApplication MapRealtimeSyncHub(this WebApplication app)
    {
        app.MapHub<SyncHub>("/hubs/sync").RequireAuthorization(PolicyNames.OnlyRegisteredUsers);
        return app;
    }
}
