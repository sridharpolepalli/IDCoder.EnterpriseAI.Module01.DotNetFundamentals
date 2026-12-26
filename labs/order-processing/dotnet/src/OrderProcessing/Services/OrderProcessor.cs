using OrderProcessing.Contracts;
using OrderProcessing.Exceptions;
using OrderProcessing.Models;

namespace OrderProcessing.Services;

public sealed class OrderProcessor
{
    private readonly IOrderValidator _validator;
    private readonly IInventoryStore _inventory;
    private readonly IPricingService _pricing;

    public OrderProcessor(IOrderValidator validator, IInventoryStore inventory, IPricingService pricing)
    {
        _validator = validator;
        _inventory = inventory;
        _pricing = pricing;
    }

    public event EventHandler<ProcessedOrder>? OrderProcessed;

    public ProcessedOrder Process(Order order)
    {
        try
        {
            _validator.Validate(order);

            foreach (OrderLine line in order.Lines)
            {
                InventoryItem item = _inventory.GetRequired(line.Sku);
                if (item.QuantityOnHand < line.Quantity)
                {
                    throw new InsufficientInventoryException(line.Sku, line.Quantity, item.QuantityOnHand);
                }
            }

            foreach (OrderLine line in order.Lines)
            {
                _inventory.Reserve(line.Sku, line.Quantity);
            }

            (decimal discount, decimal tax, decimal total) = _pricing.Price(order);
            order.Status = OrderStatus.Completed;

            var result = new ProcessedOrder(
                order.OrderId,
                order.Customer.Name,
                order.Status,
                order.Subtotal,
                discount,
                tax,
                total,
                "Completed");

            OrderProcessed?.Invoke(this, result);
            return result;
        }
        catch (OrderProcessingException ex)
        {
            order.Status = OrderStatus.Rejected;
            var result = new ProcessedOrder(
                order.OrderId,
                order.Customer.Name,
                order.Status,
                order.Subtotal,
                0,
                0,
                0,
                ex.Message);

            OrderProcessed?.Invoke(this, result);
            return result;
        }
    }

    public async Task<ProcessedOrder> ProcessAsync(Order order, CancellationToken cancellationToken = default)
    {
        foreach (OrderLine line in order.Lines)
        {
            await _inventory.GetRequiredAsync(line.Sku, cancellationToken);
        }

        return Process(order);
    }
}
