using OrderProcessing.Contracts;
using OrderProcessing.Models;

namespace OrderProcessing.Services;

public sealed class PricingService : IPricingService
{
    public const decimal TaxRate = 0.08m;

    public (decimal Discount, decimal Tax, decimal Total) Price(Order order)
    {
        decimal discountRate = order.Customer.Tier.Equals("Gold", StringComparison.OrdinalIgnoreCase) ? 0.10m : 0.00m;
        decimal discount = decimal.Round(order.Subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
        decimal taxable = order.Subtotal - discount;
        decimal tax = decimal.Round(taxable * TaxRate, 2, MidpointRounding.AwayFromZero);
        decimal total = taxable + tax;
        return (discount, tax, total);
    }
}
