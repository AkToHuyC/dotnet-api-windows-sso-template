using System.Collections.Concurrent;
using System.Linq.Expressions;
using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common.PostProcessors;

sealed class ResponseSender : IGlobalPostProcessor
{
    public Task PostProcessAsync(IPostProcessorContext ctx, CancellationToken ct)
    {
        if (ctx.HttpContext.ResponseStarted() || ctx.Response is not IErrorOr errorOr)
            return Task.CompletedTask;

        if (!errorOr.IsError)
        {
            var t = errorOr.GetType();
            var inner = t.IsGenericType ? t.GetGenericArguments()[0] : null;

            if (inner is not null && inner.IsCreatedLike())
                return ctx.HttpContext.Response.SendAsync<object?>(null, StatusCodes.Status201Created,
                    cancellation: ct);

            return ErrorOrHttpExtensions.IsVoidLikeErrorOr(errorOr)
                ? ctx.HttpContext.Response.SendNoContentAsync(ct)
                : ctx.HttpContext.Response.SendAsync(GetValueFromErrorOr(errorOr), cancellation: ct);
        }

        var errors = (errorOr.Errors ?? Enumerable.Empty<Error>()).ToList();
        if (errors.Count == 0)
        {
            var unknown = new FastEndpoints.ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An unexpected error occurred.",
                Instance = ctx.HttpContext.Request.Path,
                TraceId = ctx.HttpContext.TraceIdentifier,
                Errors = []
            };

            return ctx.HttpContext.Response.SendAsync(unknown, StatusCodes.Status500InternalServerError,
                cancellation: ct);
        }
        
        if (errors.All(e => e.Type == ErrorType.Validation))
        {
            return ctx.HttpContext.Response.SendErrorsAsync(
                failures: errors.ToValidationFailures(),
                cancellation: ct);
        }
        
        var status = errors.ToStatusCode();
        var primary = errors.FirstOrDefault(e => e.Type != ErrorType.Validation);
        if (primary.Equals(default(Error))) primary = errors[0]; // Error - struct

        var pd = new FastEndpoints.ProblemDetails
        {
            Status = status,
            Detail = string.IsNullOrWhiteSpace(primary.Description) ? primary.Type.ToString() : primary.Description,
            Instance = ctx.HttpContext.Request.Path,
            TraceId = ctx.HttpContext.TraceIdentifier,
            Errors = errors.Select(e => new FastEndpoints.ProblemDetails.Error
            {
                Name = string.IsNullOrWhiteSpace(e.Code) ? e.Type.ToString() : e.Code,
                Reason = string.IsNullOrWhiteSpace(e.Description) ? e.Type.ToString() : e.Description,
                Code = string.IsNullOrWhiteSpace(e.Code) ? null : e.Code
            }).ToArray()
        };

        return ctx.HttpContext.Response.SendAsync(pd, statusCode: status, cancellation: ct);
    }

    private static readonly ConcurrentDictionary<Type, Func<object, object>> ValueAccessors = new();

    private static object GetValueFromErrorOr(object errorOr)
    {
        ArgumentNullException.ThrowIfNull(errorOr);
        var tErrorOr = errorOr.GetType();

        if (!tErrorOr.IsGenericType || tErrorOr.GetGenericTypeDefinition() != typeof(ErrorOr<>))
            throw new InvalidOperationException("The provided object is not an instance of ErrorOr<>.");

        return ValueAccessors.GetOrAdd(tErrorOr, CreateValueAccessor)(errorOr);

        static Func<object, object> CreateValueAccessor(Type errorOrType)
        {
            var p = Expression.Parameter(typeof(object), "errorOr");
            return Expression.Lambda<Func<object, object>>(
                    Expression.Convert(
                        Expression.Property(
                            Expression.Convert(p, errorOrType),
                            "Value"),
                        typeof(object)),
                    p)
                .Compile();
        }
    }
}