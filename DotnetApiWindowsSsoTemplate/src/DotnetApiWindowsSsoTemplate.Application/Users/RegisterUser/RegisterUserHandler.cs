using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;

public sealed record RegisterUserCommand(string Email, Guid RoleId);

public sealed class RegisterUserHandler(IDomainUserRepository directory, IRoleRepository roles, IUserRegistrationStore store, ISyncEventPublisher sync)
{
    public async Task<ErrorOr<Guid>> HandleAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        var email = Email.From(command.Email);
        var directoryUser = directory.GetByEmail(email);
        if (directoryUser.IsError) return AppUserErrors.DomainUserNotFoundByEmail(email);
        var role = await roles.FindByIdAsync(command.RoleId, ct);
        if (role.IsError) return role.Errors;
        if (role.Value is null) return RoleErrors.NotFoundById(command.RoleId);
        var created = await store.RegisterAsync(directoryUser.Value, role.Value, ct);
        if (created.IsError) return created.Errors;
        await sync.PublishEntityChangedAsync(SyncEntityChanged.Created(SyncEntity.Users, created.Value), ct);
        return created.Value;
    }
}
