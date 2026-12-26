using OrderProcessing.Contracts;
using OrderProcessing.Exceptions;
using OrderProcessing.Models;

namespace OrderProcessing.Services;

public sealed class InMemoryInventoryStore : IInventoryStore
{
    private readonly Dictionary<string, InventoryItem> _items;

    public InMemoryInventoryStore(IEnumerable<InventoryItem> items)
    {
        _items = items.ToDictionary(item => item.Sku, StringComparer.OrdinalIgnoreCase);
    }

    public InventoryItem GetRequired(string sku)
    {
        if (!_items.TryGetValue(sku, out InventoryItem? item))
        {
            throw new OrderValidationException($"Unknown SKU {sku}.");
        }

        return item;
    }

    public Task<InventoryItem> GetRequiredAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetRequired(sku));
    }

    public void Reserve(string sku, int quantity)
    {
        InventoryItem item = GetRequired(sku);
        if (item.QuantityOnHand < quantity)
        {
            throw new InsufficientInventoryException(sku, quantity, item.QuantityOnHand);
        }

        item.QuantityOnHand -= quantity;
    }
}
