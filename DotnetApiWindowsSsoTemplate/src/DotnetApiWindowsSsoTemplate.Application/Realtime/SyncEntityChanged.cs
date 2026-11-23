namespace DotnetApiWindowsSsoTemplate.Application.Realtime;

public sealed record SyncEntityChanged
{
    public SyncEntityChanged(SyncEntity entity, SyncEventAction action, Guid? id = null)
    {
        Entity = entity ?? throw new ArgumentNullException(nameof(entity));
        Action = action;
        Id = id;
    }

    public SyncEntity Entity { get; }
    public SyncEventAction Action { get; }
    public Guid? Id { get; }

    public static SyncEntityChanged Created(SyncEntity entity, Guid? id = null) =>
        new(entity, SyncEventAction.Created, id);

    public static SyncEntityChanged Updated(SyncEntity entity, Guid? id = null) =>
        new(entity, SyncEventAction.Updated, id);

    public static SyncEntityChanged Deleted(SyncEntity entity, Guid? id = null) =>
        new(entity, SyncEventAction.Deleted, id);
}
