using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles;

public static class DependencyInjection
{
    public static IServiceCollection AddRoles(this IServiceCollection services)
    {
        services.AddScoped<IRoleRepository, RoleRepository>();

        return services;
    }
}
