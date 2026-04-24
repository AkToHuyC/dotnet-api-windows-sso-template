using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Endpoints.Extensions;

public static class ResponseSenderExtensions
{
    public static Task NotFoundAsync(this IResponseSender sender, object body, CancellationToken ct = default)
        => sender.HttpContext.Response.SendAsync(body, StatusCodes.Status404NotFound, cancellation: ct);
    
    public static Task ConflictAsync(this IResponseSender sender, object body, CancellationToken ct = default)
        => sender.HttpContext.Response.SendAsync(body, StatusCodes.Status409Conflict, cancellation: ct);
}