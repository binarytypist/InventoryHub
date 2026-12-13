using InventoryHub.Application.Events;

namespace InventoryHub.Application.Abstractions;

public interface IOrderEventPublisher
{
    Task PublishAsync(
        OrderCreatedEvent orderEvent,
        CancellationToken cancellationToken = default);
}