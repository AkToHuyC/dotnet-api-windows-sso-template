using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, Guid RoleId);

public sealed class UpdateUserHandler(IAppUserRepository users, IRoleRepository roles, ICurrentUserProvider currentUser, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Updated>> HandleAsync(UpdateUserCommand command, CancellationToken ct = default)
    {
        var current = currentUser.GetCurrentUser();
        if (current.IsError) return current.Errors;
        if (current.Value.Id == command.Id) return AppUserErrors.CannotChangeOwnRole();
        var role = await roles.FindByIdAsync(command.RoleId, ct);
        if (role.IsError) return role.Errors;
        if (role.Value is null) return RoleErrors.NotFoundById(command.RoleId);
        var user = await users.FindForUpdateAsync(command.Id, ct);
        if (user.IsError) return user.Errors;
        user.Value.ChangeRole(role.Value);
        var saved = await users.SaveAsync(user.Value, ct);
        if (saved.IsError) return saved.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Updated(SyncEntity.Users, command.Id), ct);
        return saved;
    }
}
