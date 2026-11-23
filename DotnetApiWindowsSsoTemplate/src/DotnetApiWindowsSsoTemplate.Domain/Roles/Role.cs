namespace DotnetApiWindowsSsoTemplate.Domain.Roles;

/// <summary>Role names are user-defined. Administrator privilege always implies write permission.</summary>
public sealed class Role
{
    private Role() { } // EF Core

    public Role(Guid id, string name, bool isAdmin, bool canModifyData)
    {
        Id = id;
        UpdateName(name);
        ChangePermissions(isAdmin, canModifyData);
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool IsAdmin { get; private set; }
    public bool CanModifyData { get; private set; }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name must not be empty.", nameof(name));
        Name = name.Trim();
    }

    public void ChangePermissions(bool isAdmin, bool canModifyData)
    {
        IsAdmin = isAdmin;
        CanModifyData = isAdmin || canModifyData;
    }
}
