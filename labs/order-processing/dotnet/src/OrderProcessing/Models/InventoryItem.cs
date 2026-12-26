namespace OrderProcessing.Models;

public sealed class InventoryItem
{
    public required string Sku { get; init; }
    public required string Name { get; init; }
    public int QuantityOnHand { get; set; }
}
