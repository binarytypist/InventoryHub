
namespace InventoryHub.Application.Events;

public class ProductCreatedEvent
{
    public Guid ProductId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
