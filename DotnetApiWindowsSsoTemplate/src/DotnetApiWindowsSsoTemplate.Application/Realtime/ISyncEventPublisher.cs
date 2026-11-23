namespace DotnetApiWindowsSsoTemplate.Application.Realtime;

public interface ISyncEventPublisher
{
    Task PublishEntityChangedAsync(
        SyncEntityChanged change,
        CancellationToken cancellationToken = default);
}
