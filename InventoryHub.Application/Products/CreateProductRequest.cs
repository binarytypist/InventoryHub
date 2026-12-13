
namespace InventoryHub.Application.Products;

public class CreateProductRequest
{
    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public int InitialQuantity { get; set; }

    public int ReorderLevel { get; set; }
}
