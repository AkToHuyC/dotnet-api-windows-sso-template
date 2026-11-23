using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Middlewares;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Server.IISIntegration;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth;

public static class DependencyInjection
{
    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment env)
    {
        services.Configure<DevAuthOptions>(configuration.GetSection("DevAuth"));
        services.Configure<FirstAdminBootstrapOptions>(configuration.GetSection("FirstAdminBootstrap"));
        
        var devAuthEnabled = env.IsDevelopment() &&
                             configuration.GetValue<bool>("DevAuth:Enabled");
        
        var defaultScheme = devAuthEnabled
            ? DevAuthenticationDefaults.Scheme
            : IISDefaults.AuthenticationScheme;
        
        var auth = services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = defaultScheme;
            options.DefaultChallengeScheme = defaultScheme;
            options.DefaultForbidScheme = defaultScheme;
            options.DefaultScheme = defaultScheme;
        });

        if (devAuthEnabled)
        {
            auth.AddScheme<AuthenticationSchemeOptions, DevAuthenticationHandler>(
                DevAuthenticationDefaults.Scheme,
                _ => { });
        }
        
        services.AddAuthorization(options =>
         {
             var onlyRegisteredUsersPolicy = new AuthorizationPolicyBuilder()
                 .RequireAuthenticatedUser()
                 .AddRequirements(new OnlyAppUserRequirement())
                 .Build();
             
             var onlyAdminsPolicy = new AuthorizationPolicyBuilder()
                 .RequireAuthenticatedUser()
                 .AddRequirements(new OnlyAdminRequirement())
                 .Build();
        
             options.AddPolicy(PolicyNames.CanModifyData, new AuthorizationPolicyBuilder()
                 .RequireAuthenticatedUser()
                 .AddRequirements(new OnlyAppUserRequirement(), new CanModifyDataRequirement())
                 .Build());
             options.AddPolicy(PolicyNames.OnlyRegisteredUsers, onlyRegisteredUsersPolicy);
             options.AddPolicy(PolicyNames.OnlyAdmins, onlyAdminsPolicy);
             
             options.DefaultPolicy = onlyRegisteredUsersPolicy;
             options.FallbackPolicy = options.DefaultPolicy;
         });

        services.AddScoped<UserContextMiddleware>();
        services.AddScoped<IUserContextAccessor, UserContextAccessor>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
        services.AddScoped<IAuthorizationHandler, OnlyAppUserRequirementHandler>();
        services.AddScoped<IAuthorizationHandler, OnlyAdminRequirementHandler>();
        services.AddScoped<IAuthorizationHandler, CanModifyDataRequirementHandler>();

        return services;
    }
}

