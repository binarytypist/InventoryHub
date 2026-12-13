
using InventoryHub.Application.Events;

namespace InventoryHub.Application.Abstractions;

public interface ILowStockNotifier
{
    Task NotifyAsync(
        LowStockEvent notification,
        CancellationToken cancellationToken = default);
}
