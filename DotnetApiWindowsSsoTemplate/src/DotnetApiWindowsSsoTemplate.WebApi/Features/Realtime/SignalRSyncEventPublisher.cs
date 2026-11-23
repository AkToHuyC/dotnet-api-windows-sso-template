using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Realtime;

/// <summary>Best-effort notifications. A failed push must never invalidate an already committed write.</summary>
public sealed class SignalRSyncEventPublisher(IHubContext<SyncHub> hub, ICurrentUserService currentUser, ILogger<SignalRSyncEventPublisher> logger) : ISyncEventPublisher
{
    public async Task PublishEntityChangedAsync(SyncEntityChanged change, CancellationToken cancellationToken = default)
    {
        var user = currentUser.User;
        try
        {
            await hub.Clients.All.SendAsync("entityChanged", new
            {
                Entity = change.Entity.Value,
                Action = change.Action.ToString().ToLowerInvariant(),
                Id = change.Id,
                ChangedByUserId = user.IsError ? (Guid?)null : user.Value.Id
            }, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Realtime notification was not delivered: {Entity} {Action}", change.Entity, change.Action);
        }
    }
}
