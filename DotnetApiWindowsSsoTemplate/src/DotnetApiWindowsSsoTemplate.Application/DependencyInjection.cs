using DotnetApiWindowsSsoTemplate.Application.Auth.GetMe;
using DotnetApiWindowsSsoTemplate.Application.Auth.ResolveSession;
using DotnetApiWindowsSsoTemplate.Application.Roles.CreateRole;
using DotnetApiWindowsSsoTemplate.Application.Roles.UpdateRole;
using DotnetApiWindowsSsoTemplate.Application.Roles.DeleteRole;
using DotnetApiWindowsSsoTemplate.Application.Roles.GetRoles;
using DotnetApiWindowsSsoTemplate.Application.Roles.GetRoleById;
using DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;
using DotnetApiWindowsSsoTemplate.Application.Users.UpdateUser;
using DotnetApiWindowsSsoTemplate.Application.Users.DeleteUser;
using DotnetApiWindowsSsoTemplate.Application.Users.GetUsers;
using DotnetApiWindowsSsoTemplate.Application.Users.GetUserById;
using DotnetApiWindowsSsoTemplate.Application.Users.LookupUsers;
using Microsoft.Extensions.DependencyInjection;

namespace DotnetApiWindowsSsoTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateRoleHandler>();
        services.AddScoped<UpdateRoleHandler>();
        services.AddScoped<DeleteRoleHandler>();
        services.AddScoped<GetRolesHandler>();
        services.AddScoped<GetRoleByIdHandler>();
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<DeleteUserHandler>();
        services.AddScoped<GetUsersHandler>();
        services.AddScoped<GetUserByIdHandler>();
        services.AddScoped<LookupUsersHandler>();
        services.AddScoped<GetMeHandler>();
        services.AddScoped<ResolveSessionHandler>();
        return services;
    }
}
