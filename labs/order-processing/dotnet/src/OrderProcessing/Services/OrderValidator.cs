using OrderProcessing.Contracts;
using OrderProcessing.Exceptions;
using OrderProcessing.Models;

namespace OrderProcessing.Services;

public sealed class OrderValidator : IOrderValidator
{
    public void Validate(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.OrderId))
        {
            throw new OrderValidationException("OrderId is required.");
        }

        if (order.Lines.Count == 0)
        {
            throw new OrderValidationException($"Order {order.OrderId} has no lines.");
        }

        foreach (OrderLine line in order.Lines)
        {
            if (string.IsNullOrWhiteSpace(line.Sku))
            {
                throw new OrderValidationException($"Order {order.OrderId} contains a blank SKU.");
            }

            if (line.Quantity <= 0)
            {
                throw new OrderValidationException($"Order {order.OrderId} has a non-positive quantity for {line.Sku}.");
            }

            if (line.UnitPrice < 0)
            {
                throw new OrderValidationException($"Order {order.OrderId} has a negative price for {line.Sku}.");
            }
        }
    }
}
