using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.DeleteRole;

public sealed record DeleteRoleCommand(Guid Id);

public sealed class DeleteRoleHandler(IRoleRepository roles, ICurrentUserProvider currentUser, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Deleted>> HandleAsync(DeleteRoleCommand command, CancellationToken ct = default)
    {
        var current = currentUser.GetCurrentUser();
        if (current.IsError) return current.Errors;
        if (current.Value.RoleId == command.Id) return RoleErrors.CannotDeleteCurrentRole();
        var fetched = await roles.FindByIdAsync(command.Id, ct);
        if (fetched.IsError) return fetched.Errors;
        if (fetched.Value is null) return RoleErrors.NotFoundById(command.Id);
        var isInUse = await roles.IsInUseAsync(command.Id, ct);
        if (isInUse.IsError) return isInUse.Errors;
        if (isInUse.Value) return RoleErrors.CannotDeleteInUse(command.Id);
        var saved = await roles.DeleteAsync(fetched.Value, ct);
        if (saved.IsError) return saved.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Deleted(SyncEntity.Roles, command.Id), ct);
        return saved;
    }
}
