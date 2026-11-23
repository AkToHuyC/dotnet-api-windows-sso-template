using System.Text.Json;
using System.Threading.RateLimiting;
using DotnetApiWindowsSsoTemplate.WebApi.Common.Converters;
using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.HealthChecks;
using DotnetApiWindowsSsoTemplate.WebApi.Common.Options;
using DotnetApiWindowsSsoTemplate.WebApi.Common.PostProcessors;
using ErrorOr;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common;

public static class DependencyInjection
{
    private const string CorsPolicyName = "AppCors";
    private static readonly JsonSerializerOptions HealthCheckJsonOptions = new(JsonSerializerDefaults.Web);

    public static IServiceCollection AddAppCors(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(AppCorsOptions.SectionName).Get<AppCorsOptions>() ?? new AppCorsOptions();

        services.AddCors(cors =>
        {
            cors.AddPolicy(CorsPolicyName, policy =>
            {
                var origins = options.GetAllowedOrigins();

                if (!options.Enabled || origins.Length == 0)
                {
                    return;
                }

                policy
                    .WithOrigins(origins)
                    .WithMethods(options.GetAllowedMethods())
                    .WithHeaders(options.GetAllowedHeaders());

                if (options.AllowCredentials)
                {
                    policy.AllowCredentials();
                }
            });
        });

        return services;
    }

    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck(
                "self",
                () => HealthCheckResult.Healthy("The API process is running."),
                tags: ["live"])
            .AddCheck<TemplateDbHealthCheck>(
                "template-db",
                tags: ["ready"]);

        return services;
    }

    public static IServiceCollection AddAppOpenApi(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(AppOpenApiOptions.SectionName).Get<AppOpenApiOptions>() ?? new AppOpenApiOptions();

        if (!options.Enabled)
        {
            return services;
        }

        services.SwaggerDocument(document =>
        {
            document.ShortSchemaNames = true;
            document.ExcludeNonFastEndpoints = true;
            document.DocumentSettings = settings =>
            {
                settings.DocumentName = options.GetDocumentName();
                settings.Title = options.GetTitle();
                settings.Version = options.GetVersion();
            };
        });

        return services;
    }

    public static IServiceCollection AddAppRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(AppRateLimitOptions.SectionName).Get<AppRateLimitOptions>() ?? new AppRateLimitOptions();

        if (!options.Enabled)
        {
            return services;
        }

        var permitLimit = options.GetPermitLimit();
        var window = options.GetWindow();
        var strictPermitLimit = options.GetStrictPermitLimit();
        var strictWindow = options.GetStrictWindow();
        var strictPrefixes = options.GetStrictPathPrefixes();
        var ignoredPrefixes = options.GetIgnoredPathPrefixes();

        services.AddRateLimiter(rateLimiterOptions =>
        {
            rateLimiterOptions.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var path = context.Request.Path.Value ?? string.Empty;
                if (MatchesAnyPrefix(path, ignoredPrefixes))
                {
                    return RateLimitPartition.GetNoLimiter(BuildPartitionKey(context, "ignored"));
                }

                var isStrictPath = MatchesAnyPrefix(path, strictPrefixes);
                var bucket = isStrictPath ? "strict" : "default";

                return RateLimitPartition.GetFixedWindowLimiter(
                    BuildPartitionKey(context, bucket),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = isStrictPath ? strictPermitLimit : permitLimit,
                        Window = isStrictPath ? strictWindow : window,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                        AutoReplenishment = true,
                    });
            });

            rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            rateLimiterOptions.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/problem+json; charset=utf-8";

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString();
                }

                var payload = new
                {
                    type = "https://httpstatuses.com/429",
                    title = "Too Many Requests",
                    status = StatusCodes.Status429TooManyRequests,
                    detail = "Request rate limit exceeded. Retry later.",
                };

                await context.HttpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(payload, HealthCheckJsonOptions),
                    cancellationToken);
            };
        });

        return services;
    }

    public static WebApplication UseAppCors(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<AppCorsOptions>>().Value;

        if (options.Enabled && options.GetAllowedOrigins().Length > 0)
        {
            app.UseCors(CorsPolicyName);
        }

        return app;
    }

    public static WebApplication UseAppFastEndpoints(this WebApplication app)
    {
        app.UseFastEndpoints(c =>
        {
            c.Serializer.Options.Converters.Add(new DateOnlyJsonConverter());

            c.Errors.UseProblemDetails();

            c.Endpoints.Configurator = ep =>
            {
                var t = ep.ResDtoType;
                if (!t.IsGenericType || t.GetGenericTypeDefinition() != typeof(ErrorOr<>))
                    return;

                ep.DontAutoSendResponse();
                ep.PostProcessor<ResponseSender>(Order.After);

                var inner = t.GetGenericArguments()[0];

                var status = inner.IsCreatedLike()
                    ? StatusCodes.Status201Created
                    : inner.IsNoContentLike()
                        ? StatusCodes.Status204NoContent
                        : StatusCodes.Status200OK;

                ep.Description(b => b.ClearDefaultProduces()
                    .Produces(
                        statusCode: status,
                        responseType: status == StatusCodes.Status200OK ? inner : null)
                    .ProducesProblemDetails());
            };
        });

        return app;
    }

    public static WebApplication UseAppOpenApi(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<AppOpenApiOptions>>().Value;

        if (!options.Enabled)
        {
            return app;
        }

        app.UseSwaggerGen(
            openApi =>
            {
                openApi.DocumentName = options.GetDocumentName();
                openApi.Path = options.GetJsonPath();
            },
            ui =>
            {
                ui.Path = options.GetUiPath();
                ui.DocumentTitle = options.GetTitle();
                ui.DocumentPath = options.GetResolvedJsonPath();
                ui.EnableTryItOut = true;
                ui.WithCredentials = true;
            });

        return app;
    }

    public static WebApplication UseAppRateLimiting(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<AppRateLimitOptions>>().Value;

        if (options.Enabled)
        {
            app.UseRateLimiter();
        }

        return app;
    }

    public static WebApplication MapAppHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks(
                "/health/live",
                new HealthCheckOptions
                {
                    Predicate = registration => registration.Tags.Contains("live"),
                    ResponseWriter = WriteHealthCheckResponseAsync,
                })
            .AllowAnonymous();

        app.MapHealthChecks(
                "/health/ready",
                new HealthCheckOptions
                {
                    Predicate = registration => registration.Tags.Contains("ready"),
                    ResponseWriter = WriteHealthCheckResponseAsync,
                })
            .AllowAnonymous();

        return app;
    }

    private static Task WriteHealthCheckResponseAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration,
            checks = report.Entries.ToDictionary(
                entry => entry.Key,
                entry => new
                {
                    status = entry.Value.Status.ToString(),
                    description = entry.Value.Description,
                    duration = entry.Value.Duration,
                    error = entry.Value.Exception?.Message,
                }),
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload, HealthCheckJsonOptions));
    }

    private static bool MatchesAnyPrefix(string path, IReadOnlyCollection<string> prefixes)
    {
        return prefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildPartitionKey(HttpContext context, string bucket)
    {
        var identity = context.User.Identity;
        var userKey = identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(identity.Name)
            ? identity.Name
            : context.Connection.RemoteIpAddress?.ToString() ?? "anonymous";

        return $"{bucket}:{userKey}";
    }
}
