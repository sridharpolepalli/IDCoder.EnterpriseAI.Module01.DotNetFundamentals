using OrderProcessing.Models;

namespace OrderProcessing.Contracts;

public interface IPricingService
{
    (decimal Discount, decimal Tax, decimal Total) Price(Order order);
}
