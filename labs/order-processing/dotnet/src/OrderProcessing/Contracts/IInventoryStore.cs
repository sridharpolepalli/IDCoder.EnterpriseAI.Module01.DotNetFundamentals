using OrderProcessing.Models;

namespace OrderProcessing.Contracts;

public interface IInventoryStore
{
    InventoryItem GetRequired(string sku);
    Task<InventoryItem> GetRequiredAsync(string sku, CancellationToken cancellationToken = default);
    void Reserve(string sku, int quantity);
}
