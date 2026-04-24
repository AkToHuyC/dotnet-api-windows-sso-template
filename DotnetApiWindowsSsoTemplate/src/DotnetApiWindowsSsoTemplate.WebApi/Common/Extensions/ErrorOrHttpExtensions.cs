using ErrorOr;
using FluentValidation.Results;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;

public static class ErrorOrHttpExtensions
{
    public static bool IsCreatedLike(this Type t) => t == typeof(Created);

    public static bool IsNoContentLike(this Type t)
        => t == typeof(Success) || t == typeof(Updated) || t == typeof(Deleted);

    public static bool IsVoidLikeErrorOr(object errorOr)
    {
        var t = errorOr.GetType();
        if (!t.IsGenericType || t.GetGenericTypeDefinition() != typeof(ErrorOr<>))
            return false;

        var inner = t.GetGenericArguments()[0];
        return inner.IsNoContentLike();
    }
    
    public static int ToStatusCode(this IEnumerable<Error> errors)
    {
        var list = errors as IList<Error> ?? errors.ToList();

        if (list.Any(e => e.Type == ErrorType.Unauthorized)) return StatusCodes.Status401Unauthorized;
        if (list.Any(e => e.Type == ErrorType.Forbidden)) return StatusCodes.Status403Forbidden;
        if (list.Any(e => e.Type == ErrorType.NotFound)) return StatusCodes.Status404NotFound;
        if (list.Any(e => e.Type == ErrorType.Conflict)) return StatusCodes.Status409Conflict;
        if (list.Any(e => e.Type == ErrorType.Validation)) return StatusCodes.Status400BadRequest;

        return StatusCodes.Status500InternalServerError;
    }
    
    public static List<ValidationFailure> ToValidationFailures(this IEnumerable<Error> errors)
        => errors.Select(e => new ValidationFailure(
                string.IsNullOrWhiteSpace(e.Code) ? e.Type.ToString() : e.Code,
                string.IsNullOrWhiteSpace(e.Description) ? e.Type.ToString() : e.Description))
            .ToList();
    
    public static ErrorOr<TResult> MapValue<TSource, TResult>(
        this ErrorOr<TSource> source,
        Func<TSource, TResult> map)
        => source.IsError ? ErrorOr<TResult>.From(source.Errors) : map(source.Value);
    
    public static ErrorOr<Success> MapToSuccess<TSource>(this ErrorOr<TSource> source)
        => source.IsError ? ErrorOr<Success>.From(source.Errors) : Result.Success;
    
    public static async Task<ErrorOr<TResult>> MapValueAsync<TSource, TResult>(
        this Task<ErrorOr<TSource>> task,
        Func<TSource, TResult> map)
    {
        var source = await task.ConfigureAwait(false);
        return source.IsError ? ErrorOr<TResult>.From(source.Errors) : map(source.Value);
    }

    public static async Task<ErrorOr<Success>> MapToSuccessAsync<TSource>(
        this Task<ErrorOr<TSource>> task)
    {
        var source = await task.ConfigureAwait(false);
        return source.IsError ? ErrorOr<Success>.From(source.Errors) : Result.Success;
    }
}