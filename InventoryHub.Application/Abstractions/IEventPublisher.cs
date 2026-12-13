namespace InventoryHub.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(
        string topic,
        string key,
        T message,
        CancellationToken cancellationToken = default);
}