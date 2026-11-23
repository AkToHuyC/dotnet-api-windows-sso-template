using DotnetApiWindowsSsoTemplate.Application.Abstractions;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Application.Roles.CreateRole;
using DotnetApiWindowsSsoTemplate.Application.Roles.DeleteRole;
using DotnetApiWindowsSsoTemplate.Application.Roles.Repositories;
using DotnetApiWindowsSsoTemplate.Application.Roles.UpdateRole;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Application;

public sealed class RoleHandlerTests
{
    [Fact]
    public async Task CreateRole_NormalizesAdminPermissionsAndPublishesAfterSave()
    {
        var roles = new FakeRoles();
        var events = new FakePublisher();
        var handler = new CreateRoleHandler(roles, events);

        var result = await handler.HandleAsync(new CreateRoleCommand(" Admin ", true, false), TestContext.Current.CancellationToken);

        Assert.False(result.IsError);
        var role = Assert.Single(roles.Roles);
        Assert.Equal("Admin", role.Name);
        Assert.True(role.IsAdmin);
        Assert.True(role.CanModifyData);
        Assert.Equal(1, events.Published);
        Assert.Equal(result.Value, events.Last!.Id);
    }

    [Fact]
    public async Task UpdateRole_PreventsOwnAdminDemotion_BeforeSaveOrEvent()
    {
        var role = new Role(Guid.NewGuid(), "Administrator", true, true);
        var roles = new FakeRoles(role);
        var events = new FakePublisher();
        var current = new FakeCurrent(new CurrentUser(Guid.NewGuid(), role.Id, true));
        var handler = new UpdateRoleHandler(roles, current, events);

        var result = await handler.HandleAsync(new UpdateRoleCommand(role.Id, "Administrator", false, false), TestContext.Current.CancellationToken);

        Assert.True(result.IsError);
        Assert.Equal("Role.SelfDemotion", result.FirstError.Code);
        Assert.True(role.IsAdmin);
        Assert.Equal(0, events.Published);
    }

    [Fact]
    public async Task DeleteRole_PreventsRemovingOwnRole()
    {
        var role = new Role(Guid.NewGuid(), "Admin", true, true);
        var events = new FakePublisher();
        var handler = new DeleteRoleHandler(new FakeRoles(role),
            new FakeCurrent(new CurrentUser(Guid.NewGuid(), role.Id, true)), events);

        var result = await handler.HandleAsync(new DeleteRoleCommand(role.Id), TestContext.Current.CancellationToken);

        Assert.True(result.IsError);
        Assert.Equal("Role.SelfDelete", result.FirstError.Code);
        Assert.Equal(0, events.Published);
    }

    [Fact]
    public async Task UpdateRole_PreservesDomainInvariant_AndPublishesOnlyAfterSave()
    {
        var role = new Role(Guid.NewGuid(), "Editors", false, false);
        var roles = new FakeRoles(role);
        var events = new FakePublisher();
        var current = new FakeCurrent(new CurrentUser(Guid.NewGuid(), Guid.NewGuid(), true));
        var handler = new UpdateRoleHandler(roles, current, events);

        var result = await handler.HandleAsync(new UpdateRoleCommand(role.Id, " Admins ", true, false), TestContext.Current.CancellationToken);

        Assert.False(result.IsError);
        Assert.True(role.IsAdmin);
        Assert.True(role.CanModifyData);
        Assert.Equal("Admins", role.Name);
        Assert.Equal(1, events.Published);
    }

    private sealed class FakeCurrent(CurrentUser value) : ICurrentUserProvider
    {
        public ErrorOr<CurrentUser> GetCurrentUser() => value;
    }

    private sealed class FakePublisher : ISyncEventPublisher
    {
        public int Published { get; private set; }
        public SyncEntityChanged? Last { get; private set; }
        public Task PublishEntityChangedAsync(SyncEntityChanged change, CancellationToken ct = default)
        {
            Published++;
            Last = change;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeRoles : IRoleRepository
    {
        public List<Role> Roles { get; } = new();
        public FakeRoles(params Role[] roles) => Roles.AddRange(roles);

        public Task<ErrorOr<IReadOnlyList<Role>>> GetAllAsync(
            CancellationToken ct = default)
        {
            IReadOnlyList<Role> result = Roles;

            return Task.FromResult(
                ErrorOrFactory.From(result));
        }

        public Task<ErrorOr<Role?>> FindByIdAsync(Guid id, CancellationToken ct = default)
        {
            Role? role = Roles.SingleOrDefault(x => x.Id == id);
            return Task.FromResult<ErrorOr<Role?>>(role);
        }

        public Task<ErrorOr<bool>> NameExistsAsync(string name, Guid? exceptId = null, CancellationToken ct = default) =>
            Task.FromResult<ErrorOr<bool>>(Roles.Any(x => x.Name == name && x.Id != exceptId));

        public Task<ErrorOr<bool>> IsInUseAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult<ErrorOr<bool>>(false);

        public Task<ErrorOr<Guid>> AddAsync(Role role, CancellationToken ct = default)
        {
            Roles.Add(role);
            return Task.FromResult<ErrorOr<Guid>>(role.Id);
        }

        public Task<ErrorOr<Updated>> UpdateAsync(Role role, CancellationToken ct = default) =>
            Task.FromResult<ErrorOr<Updated>>(Result.Updated);

        public Task<ErrorOr<Deleted>> DeleteAsync(Role role, CancellationToken ct = default)
        {
            Roles.Remove(role);
            return Task.FromResult<ErrorOr<Deleted>>(Result.Deleted);
        }
    }
}
