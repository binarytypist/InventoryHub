
using InventoryHub.Domain.Enums;

namespace InventoryHub.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = [];

    private Order() { }

    public Guid Id { get; private set; }

    public OrderStatus Status { get; private set; }

    public decimal TotalAmount =>
        _items.Sum(item => item.LineTotal);

    public DateTime CreatedAt { get; private set; }

    public DateTime? CancelledAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Order Create(IEnumerable<OrderItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var orderItems = items.ToList();

        if (orderItems.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one item.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            Status = OrderStatus.Confirmed,
            CreatedAt = DateTime.UtcNow
        };

        order._items.AddRange(orderItems);

        return order;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException(
                "Order is already cancelled.");

        Status = OrderStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }
}
