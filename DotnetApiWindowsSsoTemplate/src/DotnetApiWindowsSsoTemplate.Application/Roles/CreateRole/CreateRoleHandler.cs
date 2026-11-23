using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Roles.CreateRole;

public sealed record CreateRoleCommand(string Name, bool IsAdmin, bool CanModifyData);

public sealed class CreateRoleHandler(IRoleRepository roles, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Guid>> HandleAsync(CreateRoleCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            return RoleErrors.NameIsEmpty();
        var name = command.Name.Trim();
        var exists = await roles.NameExistsAsync(name, ct: ct);
        if (exists.IsError) return exists.Errors;
        if (exists.Value) return RoleErrors.NameAlreadyExists(name);
        var role = new Role(Guid.NewGuid(), name, command.IsAdmin, command.CanModifyData);
        var saved = await roles.AddAsync(role, ct);
        if (saved.IsError) return saved.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Created(SyncEntity.Roles, saved.Value), ct);
        return saved.Value;
    }
}
