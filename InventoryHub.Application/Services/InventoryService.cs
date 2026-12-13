
using InventoryHub.Application.Abstractions;
using InventoryHub.Application.DTOs.Inventory;
using InventoryHub.Application.Events;
using InventoryHub.Domain.Entities;
using InventoryHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryHubDbContext _context;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILowStockNotifier _lowStockNotifier;

    public InventoryService(
        IInventoryHubDbContext context,
        IEventPublisher eventPublisher,
        ILowStockNotifier lowStockNotifier)
    {
        _context = context;
        _eventPublisher = eventPublisher;
        _lowStockNotifier = lowStockNotifier;
    }

    // Increase stock when new products are purchased.
    public async Task IncreaseStockAsync(
        Guid productId,
        AdjustStockRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateQuantity(request.Quantity);

        var inventory = await GetInventoryAsync(
            productId,
            cancellationToken);

        inventory.IncreaseStock(request.Quantity);

        var movement = StockMovement.Create(
            productId,
            StockMovementType.Purchase,
            request.Quantity,
            ParseReferenceId(request.ReferenceId));

        _context.StockMovements.Add(movement);

        await _context.SaveChangesAsync(cancellationToken);

        var stockChangedEvent = new StockChangedEvent
        {
            ProductId = productId,
            MovementType = StockMovementType.Purchase.ToString(),
            Quantity = request.Quantity,
            AvailableQuantity = inventory.Quantity,
            OccurredAt = DateTime.UtcNow
        };

        // Publish stock change event to Kafka.
        await _eventPublisher.PublishAsync(
            "stock-events",
            productId.ToString(),
            stockChangedEvent,
            cancellationToken);
    }

    // Decrease stock when products are sold.
    public async Task DecreaseStockAsync(
        Guid productId,
        AdjustStockRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateQuantity(request.Quantity);

        var inventory = await GetInventoryAsync(
            productId,
            cancellationToken);

        inventory.DecreaseStock(request.Quantity);

        var movement = StockMovement.Create(
            productId,
            StockMovementType.Sale,
            request.Quantity,
            ParseReferenceId(request.ReferenceId));

        _context.StockMovements.Add(movement);

        // Save inventory and stock movement to PostgreSQL.
        await _context.SaveChangesAsync(cancellationToken);

        Console.WriteLine(
            $"Stock decreased. Product: {inventory.Product.Name}, " +
            $"Available quantity: {inventory.Quantity}, " +
            $"Reorder level: {inventory.ReorderLevel}");

        // Publish stock change event to Kafka.
        var stockChangedEvent = new StockChangedEvent
        {
            ProductId = productId,
            MovementType = StockMovementType.Sale.ToString(),
            Quantity = request.Quantity,
            AvailableQuantity = inventory.Quantity,
            OccurredAt = DateTime.UtcNow
        };

        await _eventPublisher.PublishAsync(
            "stock-events",
            productId.ToString(),
            stockChangedEvent,
            cancellationToken);

        Console.WriteLine("Stock event published to Kafka.");

        // Check whether stock is at or below the reorder level.
        if (inventory.IsLowStock())
        {
            Console.WriteLine(
                $"LOW STOCK DETECTED: {inventory.Product.Name}, " +
                $"Quantity: {inventory.Quantity}, " +
                $"Reorder Level: {inventory.ReorderLevel}");

            var notification = new LowStockEvent
            {
                ProductId = productId,
                ProductName = inventory.Product.Name,
                AvailableQuantity = inventory.Quantity,
                ReorderLevel = inventory.ReorderLevel,
                OccurredAt = DateTime.UtcNow
            };

            // Publish low-stock notification to RabbitMQ.
            await _lowStockNotifier.NotifyAsync(
                notification,
                cancellationToken);

            Console.WriteLine(
                "LOW STOCK MESSAGE PUBLISHED TO RABBITMQ.");
        }
        else
        {
            Console.WriteLine(
                $"Stock is above reorder level. " +
                $"Current quantity: {inventory.Quantity}");
        }
    }

    // Retrieve inventory together with product details.
    private async Task<InventoryItem> GetInventoryAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                p => p.Id == productId,
                cancellationToken);

        if (!productExists)
        {
            throw new KeyNotFoundException(
                "Product not found.");
        }

        var inventory = await _context.InventoryItems
            .Include(i => i.Product)
            .FirstOrDefaultAsync(
                i => i.ProductId == productId,
                cancellationToken);

        return inventory
            ?? throw new InvalidOperationException(
                "Inventory record not found.");
    }

    // Validate stock quantity.
    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }
    }

    // Parse optional reference ID.
    private static Guid? ParseReferenceId(string? referenceId)
    {
        if (string.IsNullOrWhiteSpace(referenceId))
            return null;

        if (!Guid.TryParse(referenceId, out var parsedId))
        {
            throw new ArgumentException(
                "ReferenceId must be a valid UUID.");
        }

        return parsedId;
    }

    // Retrieve stock movement history.
    public async Task<IReadOnlyList<StockMovementResponse>>
        GetStockMovementsAsync(
            Guid productId,
            CancellationToken cancellationToken = default)
    {
        var productExists = await _context.Products
            .AnyAsync(
                p => p.Id == productId,
                cancellationToken);

        if (!productExists)
        {
            throw new KeyNotFoundException(
                "Product not found.");
        }

        return await _context.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new StockMovementResponse
            {
                Id = m.Id,
                ProductId = m.ProductId,
                MovementType = m.MovementType.ToString(),
                Quantity = m.Quantity,
                ReferenceId = m.ReferenceId,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
