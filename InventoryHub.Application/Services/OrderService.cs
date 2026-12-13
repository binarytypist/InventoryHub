
using InventoryHub.Application.Abstractions;
using InventoryHub.Application.Events;
using InventoryHub.Application.Orders;
using InventoryHub.Domain.Entities;
using InventoryHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Application.Services;

public class OrderService : IOrderService
{
    private readonly IInventoryHubDbContext _context;
    private readonly IEventPublisher _eventPublisher;
    private readonly IOrderEventPublisher _orderEventPublisher;

    public OrderService(
        IInventoryHubDbContext context,
        IEventPublisher eventPublisher,
        IOrderEventPublisher orderEventPublisher)
    {
        _context = context;
        _eventPublisher = eventPublisher;
        _orderEventPublisher = orderEventPublisher;
    }

    // Create an order, deduct inventory and publish a RabbitMQ event.
    public async Task<OrderResponse> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new ArgumentException(
                "An order must contain at least one item.");
        }

        // Validate product IDs and quantities.
        if (request.Items.Any(item =>
                item.ProductId == Guid.Empty || item.Quantity <= 0))
        {
            throw new ArgumentException(
                "Every order item must have a valid product ID and quantity.");
        }

        // Avoid duplicate product lines in one order.
        if (request.Items
            .GroupBy(item => item.ProductId)
            .Any(group => group.Count() > 1))
        {
            throw new ArgumentException(
                "A product can only appear once in an order.");
        }

        var productIds = request.Items
            .Select(item => item.ProductId)
            .ToList();

        // Load products and their inventory.
        var products = await _context.Products
            .Include(product => product.Inventory)
            .Where(product => productIds.Contains(product.Id))
            .ToListAsync(cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new KeyNotFoundException(
                "One or more products could not be found.");
        }

        var productDictionary = products.ToDictionary(
            product => product.Id);

        // Validate all products before changing stock.
        foreach (var requestedItem in request.Items)
        {
            var product = productDictionary[requestedItem.ProductId];

            if (!product.IsActive)
            {
                throw new InvalidOperationException(
                    $"Product '{product.Name}' is inactive.");
            }

            if (product.Inventory is null)
            {
                throw new InvalidOperationException(
                    $"Inventory is not configured for '{product.Name}'.");
            }

            if (product.Inventory.Quantity < requestedItem.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for '{product.Name}'. " +
                    $"Available: {product.Inventory.Quantity}, " +
                    $"Requested: {requestedItem.Quantity}.");
            }
        }

        // Create order items using database prices.
        var orderItems = request.Items.Select(requestedItem =>
        {
            var product = productDictionary[requestedItem.ProductId];

            return OrderItem.Create(
                product.Id,
                product.SKU,
                product.Name,
                product.SellingPrice,
                requestedItem.Quantity);
        }).ToList();

        // Create the order aggregate.
        var order = Order.Create(orderItems);

        _context.Orders.Add(order);

        // Deduct inventory and record stock movements.
        foreach (var requestedItem in request.Items)
        {
            var product = productDictionary[requestedItem.ProductId];
            var inventory = product.Inventory!;

            inventory.DecreaseStock(requestedItem.Quantity);

            var movement = StockMovement.Create(
                product.Id,
                StockMovementType.Sale,
                requestedItem.Quantity,
                order.Id);

            _context.StockMovements.Add(movement);
        }

        // Save order, inventory and stock movements.
        await _context.SaveChangesAsync(cancellationToken);

        // Build the order-created integration event.
        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,

            Items = order.Items.Select(item => new OrderCreatedItem
            {
                ProductId = item.ProductId,
                SKU = item.SKU,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        // Publish the event to RabbitMQ.
        await _orderEventPublisher.PublishAsync(
            orderCreatedEvent,
            cancellationToken);

        return MapToResponse(order);
    }

    // Retrieve one order by ID.
    public async Task<OrderResponse?> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .FirstOrDefaultAsync(
                order => order.Id == orderId,
                cancellationToken);

        return order is null
            ? null
            : MapToResponse(order);
    }

    // Retrieve all orders, newest first.
    public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders
            .Select(MapToResponse)
            .ToList();
    }

    // Cancel an order, restore inventory and publish Kafka events.
    public async Task<OrderResponse?> CancelOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        // 1. Load the order and its items.
        var order = await _context.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(
                order => order.Id == orderId,
                cancellationToken);

        if (order is null)
            return null;

        // 2. Prevent restoring stock twice.
        if (order.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Order is already cancelled.");
        }

        // 3. Find inventory records for all ordered products.
        var productIds = order.Items
            .Select(item => item.ProductId)
            .ToList();

        var inventoryItems = await _context.InventoryItems
            .Where(inventory => productIds.Contains(inventory.ProductId))
            .ToListAsync(cancellationToken);

        var inventoryByProductId = inventoryItems
            .ToDictionary(inventory => inventory.ProductId);

        // 4. Validate all inventory records before changing anything.
        foreach (var item in order.Items)
        {
            if (!inventoryByProductId.ContainsKey(item.ProductId))
            {
                throw new InvalidOperationException(
                    $"Inventory not found for product {item.ProductId}.");
            }
        }

        // 5. Restore stock and record each cancellation movement.
        foreach (var item in order.Items)
        {
            var inventory = inventoryByProductId[item.ProductId];

            inventory.IncreaseStock(item.Quantity);

            var movement = StockMovement.Create(
                item.ProductId,
                StockMovementType.OrderCancellation,
                item.Quantity,
                order.Id);

            _context.StockMovements.Add(movement);
        }

        // 6. Change the order status.
        order.Cancel();

        // 7. Save all database changes together.
        await _context.SaveChangesAsync(cancellationToken);

        // 8. Publish one Kafka event for each restored product.
        foreach (var item in order.Items)
        {
            var inventory = inventoryByProductId[item.ProductId];

            var stockEvent = new StockChangedEvent
            {
                ProductId = item.ProductId,
                MovementType = "OrderCancellation",
                Quantity = item.Quantity,
                AvailableQuantity = inventory.Quantity,
                OccurredAt = DateTime.UtcNow
            };

            await _eventPublisher.PublishAsync(
                "stock-events",
                item.ProductId.ToString(),
                stockEvent,
                cancellationToken);
        }

        return MapToResponse(order);
    }

    // Map the domain entity to the API response DTO.
    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,

            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                SKU = item.SKU,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.LineTotal
            }).ToList()
        };
    }
}
