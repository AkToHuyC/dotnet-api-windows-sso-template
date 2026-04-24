using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features;

public static class DependencyInjection
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        return services
            .AddUsers()
            .AddRoles();
    }
}