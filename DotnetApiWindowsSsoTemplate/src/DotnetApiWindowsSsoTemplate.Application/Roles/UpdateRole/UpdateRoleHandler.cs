using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.UpdateRole;

public sealed record UpdateRoleCommand(Guid Id, string Name, bool? IsAdmin, bool? CanModifyData);

public sealed class UpdateRoleHandler(IRoleRepository roles, ICurrentUserProvider currentUser, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Updated>> HandleAsync(UpdateRoleCommand command, CancellationToken ct = default)
    {
        var current = currentUser.GetCurrentUser();
        if (current.IsError) return current.Errors;
        if (current.Value.RoleId == command.Id && current.Value.IsAdmin && command.IsAdmin == false)
            return RoleErrors.CannotRemoveAdminFromCurrentRole();
        if (string.IsNullOrWhiteSpace(command.Name)) return RoleErrors.NameIsEmpty();
        var name = command.Name.Trim();
        var fetched = await roles.FindByIdAsync(command.Id, ct);
        if (fetched.IsError) return fetched.Errors;
        if (fetched.Value is null) return RoleErrors.NotFoundById(command.Id);
        var role = fetched.Value;
        var exists = await roles.NameExistsAsync(name, role.Id, ct);
        if (exists.IsError) return exists.Errors;
        if (exists.Value) return RoleErrors.NameAlreadyExists(name);
        role.UpdateName(name);
        role.ChangePermissions(command.IsAdmin ?? role.IsAdmin, command.CanModifyData ?? role.CanModifyData);
        var saved = await roles.UpdateAsync(role, ct);
        if (saved.IsError) return saved.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Updated(SyncEntity.Roles, role.Id), ct);
        return saved;
    }
}
