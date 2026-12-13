
namespace InventoryHub.Domain.Entities;

public class OrderItem
{
    private OrderItem() { }

    public Guid Id { get; private set; }

    public Guid OrderId { get; private set; }

    public Guid ProductId { get; private set; }

    // Historical product information.
    public string SKU { get; private set; } = string.Empty;

    public string ProductName { get; private set; } = string.Empty;

    // Price at the time the order was placed.
    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    public static OrderItem Create(
        Guid productId,
        string sku,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID is required.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            SKU = sku,
            ProductName = productName,
            UnitPrice = unitPrice,
            Quantity = quantity
        };
    }
}
