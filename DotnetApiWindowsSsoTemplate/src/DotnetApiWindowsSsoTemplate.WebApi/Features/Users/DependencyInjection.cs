using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users;

public static class DependencyInjection
{
    public static IServiceCollection AddUsers(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddScoped<DomainUserRepository>();
        services.AddScoped<IDomainUserRepository>(sp =>
            new DevDomainUserRepositoryDecorator(
                sp.GetRequiredService<DomainUserRepository>(),
                sp.GetRequiredService<IWebHostEnvironment>(),
                sp.GetRequiredService<IOptions<DevAuthOptions>>(),
                sp.GetRequiredService<IOptions<DevDirectoryOptions>>()));
        services.AddScoped<IAppUserRepository, AppUserRepository>();
        services.AddScoped<IAppUserProfileSyncService, AppUserProfileSyncService>();
        services.AddScoped<IUserMapService, UserMapService>();
        
        return services;
    }
}
