namespace DotnetApiWindowsSsoTemplate.Application.Realtime;
public sealed class SyncEntity
{
    public static SyncEntity Users { get; } = new("users");
    public static SyncEntity Roles { get; } = new("roles");
    private SyncEntity(string value) => Value = value;
    public string Value { get; }
    public override string ToString() => Value;
}
