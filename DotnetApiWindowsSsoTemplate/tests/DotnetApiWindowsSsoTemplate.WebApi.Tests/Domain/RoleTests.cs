using DotnetApiWindowsSsoTemplate.Domain.Roles;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Domain;

public sealed class RoleTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    public void Creation_NormalizesAdministratorWritePermission(bool isAdmin, bool requestedModify, bool expectedModify)
    {
        var role = new Role(Guid.NewGuid(), "Custom role", isAdmin, requestedModify);
        Assert.Equal(isAdmin, role.IsAdmin);
        Assert.Equal(expectedModify, role.CanModifyData);
    }

    [Fact]
    public void PermissionUpdate_NeverLeavesAdministratorReadOnly()
    {
        var role = new Role(Guid.NewGuid(), "A", false, false);
        role.ChangePermissions(true, false);
        Assert.True(role.IsAdmin);
        Assert.True(role.CanModifyData);
        role.ChangePermissions(false, false);
        Assert.False(role.IsAdmin);
        Assert.False(role.CanModifyData);
    }

    [Fact]
    public void RoleNameIsNormalizedAndRequired()
    {
        var role = new Role(Guid.NewGuid(), "  Editor  ", false, true);
        Assert.Equal("Editor", role.Name);
        Assert.Throws<ArgumentException>(() => role.UpdateName("   "));
    }
}
