
using InventoryHub.Application.DTOs.Inventory;

namespace InventoryHub.Application.Services;

public interface IInventoryService
{
    Task IncreaseStockAsync(
        Guid productId,
        AdjustStockRequest request,
        CancellationToken cancellationToken = default);

    Task DecreaseStockAsync(
        Guid productId,
        AdjustStockRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovementResponse>> GetStockMovementsAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}