using DotnetApiWindowsSsoTemplate.Application;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Realtime;
using DotnetApiWindowsSsoTemplate.WebApi.Common;
using DotnetApiWindowsSsoTemplate.WebApi.Common.Options;
using DotnetApiWindowsSsoTemplate.WebApi.Features;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Middlewares;
using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence;
using DotnetApiWindowsSsoTemplate.WebApi.Persistence.Extensions;
using FastEndpoints;

const string MigrateDatabaseCommand = "--migrate";

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables(prefix: "APP_");

var host = builder.WebHost;
var services = builder.Services;
var configuration = builder.Configuration;
{
    host.UseIISIntegration();

    services.Configure<DevDirectoryOptions>(configuration.GetSection("DevDirectory"));
    services.Configure<AppCorsOptions>(configuration.GetSection(AppCorsOptions.SectionName));
    services.Configure<AppOpenApiOptions>(configuration.GetSection(AppOpenApiOptions.SectionName));
    services.Configure<AppRateLimitOptions>(configuration.GetSection(AppRateLimitOptions.SectionName));
    services.Configure<AppUserProfileSyncOptions>(configuration.GetSection(AppUserProfileSyncOptions.SectionName));
    services.Configure<LdapDirectoryOptions>(configuration.GetSection(LdapDirectoryOptions.SectionName));

    services
        .AddAuth(configuration, builder.Environment)
        .AddPersistence(configuration)
        .AddFeatures()
        .AddApplication()
        .AddFastEndpoints()
        .AddAppCors(configuration)
        .AddAppHealthChecks()
        .AddAppOpenApi(configuration)
        .AddAppRateLimiting(configuration)
        .AddRealtimeSync();
}

var app = builder.Build();

if (args.Contains(MigrateDatabaseCommand, StringComparer.OrdinalIgnoreCase))
{
    await app.InitializeDatabaseAsync();
    return;
}

{
    app
        .UseAppCors()
        .UseAppOpenApi()
        .UseAppRateLimiting()
        .UseAuthentication()
        .UseMiddleware<UserContextMiddleware>()
        .UseAuthorization();

    app.UseAppFastEndpoints();
    app.MapAppHealthChecks();
    app.MapRealtimeSyncHub();
}

app.Run();
