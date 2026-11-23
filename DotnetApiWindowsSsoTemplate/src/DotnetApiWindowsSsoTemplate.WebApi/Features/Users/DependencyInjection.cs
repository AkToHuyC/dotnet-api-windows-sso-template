using Microsoft.Extensions.Hosting;
using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories;
using AppUserRepository = DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories.AppUserRepository;
using LdapDomainUserRepository = DotnetApiWindowsSsoTemplate.Infrastructure.Users.Repositories.DomainUserRepository;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;
using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Services;
using DotnetApiWindowsSsoTemplate.Application.Users.Services;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users;

public static class DependencyInjection
{
    public static IServiceCollection AddUsers(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddScoped<LdapDomainUserRepository>();
        services.AddScoped<IDomainUserRepository>(sp =>
            new DevDomainUserRepositoryDecorator(
                sp.GetRequiredService<LdapDomainUserRepository>(),
                sp.GetRequiredService<IHostEnvironment>(),
                sp.GetRequiredService<IOptions<DevAuthOptions>>(),
                sp.GetRequiredService<IOptions<DevDirectoryOptions>>()));
        services.AddScoped<AppUserRepository>();
        services.AddScoped<IAppUserRepository>(sp => sp.GetRequiredService<AppUserRepository>());
        services.AddScoped<IUserRegistrationStore>(sp => sp.GetRequiredService<AppUserRepository>());
        services.AddScoped<IAppUserProfileSyncService, AppUserProfileSyncService>();
        services.AddScoped<IUserMapService, UserMapService>();
        
        return services;
    }
}
