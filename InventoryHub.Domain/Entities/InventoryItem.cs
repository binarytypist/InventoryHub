namespace InventoryHub.Domain.Entities;

public class InventoryItem
{
    private InventoryItem() { }

    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public int ReorderLevel { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public Product Product { get; private set; } = null!;

    public static InventoryItem Create(
        Guid productId,
        int initialQuantity,
        int reorderLevel)
    {
        if (initialQuantity < 0)
            throw new ArgumentException("Initial quantity cannot be negative.");

        if (reorderLevel < 0)
            throw new ArgumentException("Reorder level cannot be negative.");

        return new InventoryItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Quantity = initialQuantity,
            ReorderLevel = reorderLevel,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        Quantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (Quantity < quantity)
            throw new InvalidOperationException("Insufficient stock available.");

        Quantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsLowStock() => Quantity <= ReorderLevel;
}