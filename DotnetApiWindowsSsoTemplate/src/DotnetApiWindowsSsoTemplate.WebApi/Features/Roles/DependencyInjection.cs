using DotnetApiWindowsSsoTemplate.Infrastructure.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles;

public static class DependencyInjection
{
    public static IServiceCollection AddRoles(this IServiceCollection services)
    {
        services.AddScoped<IRoleRepository, RoleRepository>();

        return services;
    }
}
