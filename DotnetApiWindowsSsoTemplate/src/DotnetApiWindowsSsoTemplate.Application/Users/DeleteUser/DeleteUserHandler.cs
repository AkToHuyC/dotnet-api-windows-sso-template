using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.DeleteUser;

public sealed record DeleteUserCommand(Guid Id);

public sealed class DeleteUserHandler(IAppUserRepository users, ICurrentUserProvider currentUser, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Deleted>> HandleAsync(DeleteUserCommand command, CancellationToken ct = default)
    {
        var current = currentUser.GetCurrentUser();
        if (current.IsError) return current.Errors;
        if (current.Value.Id == command.Id) return AppUserErrors.CannotDeleteSelf();
        var result = await users.DeleteAsync(command.Id, ct);
        if (result.IsError) return result.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Deleted(SyncEntity.Users, command.Id), ct);
        return result;
    }
}
