namespace InventoryHub.Application.Orders;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse?> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(
        CancellationToken cancellationToken = default);

    Task<OrderResponse?> CancelOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}