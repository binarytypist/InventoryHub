
namespace InventoryHub.Domain.Entities;

public class Product
{
    private Product() { }

    public Guid Id { get; private set; }

    public string SKU { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public decimal PurchasePrice { get; private set; }

    public decimal SellingPrice { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public InventoryItem? Inventory { get; private set; }

    public static Product Create(
        string sku,
        string name,
        string? description,
        decimal purchasePrice,
        decimal sellingPrice)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (purchasePrice < 0 || sellingPrice < 0)
            throw new ArgumentException("Prices cannot be negative.");

        return new Product
        {
            Id = Guid.NewGuid(),
            SKU = sku.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Description = description,
            PurchasePrice = purchasePrice,
            SellingPrice = sellingPrice,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdatePrice(
        decimal purchasePrice,
        decimal sellingPrice)
    {
        if (purchasePrice < 0 || sellingPrice < 0)
            throw new ArgumentException("Prices cannot be negative.");

        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
