using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Persistence.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<DevAuthOptions>>().Value;
        DevelopmentSeedOptions? seed = app.Environment.IsDevelopment() && options.Enabled
            ? new DevelopmentSeedOptions(options.SeedUser, options.Sid, options.Name, options.Email, options.Role)
            : null;

        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(seed);
    }
}
