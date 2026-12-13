
using InventoryHub.Application.Abstractions;
using InventoryHub.Application.Events;
using InventoryHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Application.Products;

public class ProductService : IProductService
{
    private readonly IInventoryHubDbContext _db;
    private readonly IEventPublisher _eventPublisher;

    public ProductService(
        IInventoryHubDbContext db,
        IEventPublisher eventPublisher)
    {
        _db = db;
        _eventPublisher = eventPublisher;
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = Product.Create(
            request.SKU,
            request.Name,
            request.Description,
            request.PurchasePrice,
            request.SellingPrice);

        var inventory = InventoryItem.Create(
            product.Id,
            request.InitialQuantity,
            request.ReorderLevel);

        _db.Products.Add(product);
        _db.InventoryItems.Add(inventory);

        await _db.SaveChangesAsync(cancellationToken);

        // Publish product-created event to Kafka.
        var productCreatedEvent = new ProductCreatedEvent
        {
            ProductId = product.Id,
            SKU = product.SKU,
            Name = product.Name,
            CreatedAt = product.CreatedAt
        };

        await _eventPublisher.PublishAsync(
            "product-events",
            product.Id.ToString(),
            productCreatedEvent,
            cancellationToken);

        return MapToResponse(product, inventory);
    }

    public async Task<ProductResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await _db.Products
            .Include(p => p.Inventory)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (product is null)
            return null;

        return MapToResponse(product, product.Inventory);
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products = await _db.Products
            .Include(p => p.Inventory)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return products
            .Select(p => MapToResponse(p, p.Inventory))
            .ToList();
    }

    private static ProductResponse MapToResponse(
        Product product,
        InventoryItem? inventory)
    {
        return new ProductResponse
        {
            Id = product.Id,
            SKU = product.SKU,
            Name = product.Name,
            Description = product.Description,
            PurchasePrice = product.PurchasePrice,
            SellingPrice = product.SellingPrice,
            AvailableQuantity = inventory?.Quantity ?? 0,
            ReorderLevel = inventory?.ReorderLevel ?? 0,
            IsLowStock = inventory?.IsLowStock() ?? false,
            IsActive = product.IsActive
        };
    }
}
