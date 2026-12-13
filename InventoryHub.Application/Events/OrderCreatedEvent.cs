namespace InventoryHub.Application.Events;

public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<OrderCreatedItem> Items { get; set; } = [];
}

public class OrderCreatedItem
{
    public Guid ProductId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}