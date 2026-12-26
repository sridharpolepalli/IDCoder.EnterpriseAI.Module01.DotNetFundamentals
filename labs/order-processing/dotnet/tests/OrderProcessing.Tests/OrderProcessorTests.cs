using OrderProcessing.Models;
using OrderProcessing.Reporting;
using OrderProcessing.Services;

namespace OrderProcessing.Tests;

public class OrderProcessorTests
{
    [Fact]
    public void GoldCustomerReceivesDiscountAndTax()
    {
        OrderProcessor processor = CreateProcessor(mugs: 5, tea: 5);
        Order order = CreateOrder("ORD-1", "Gold", new OrderLine("SKU-TEA", 2, 12.50m));

        ProcessedOrder result = processor.Process(order);

        Assert.Equal(OrderStatus.Completed, result.Status);
        Assert.Equal(25.00m, result.Subtotal);
        Assert.Equal(2.50m, result.Discount);
        Assert.Equal(1.80m, result.Tax);
        Assert.Equal(24.30m, result.Total);
    }

    [Fact]
    public void InsufficientInventoryRejectsOrderWithoutReservingStock()
    {
        InMemoryInventoryStore store = CreateStore(mugs: 1, tea: 5);
        var processor = new OrderProcessor(new OrderValidator(), store, new PricingService());
        Order order = CreateOrder("ORD-2", "Standard", new OrderLine("SKU-MUG", 2, 8.00m));

        ProcessedOrder result = processor.Process(order);

        Assert.Equal(OrderStatus.Rejected, result.Status);
        Assert.Contains("SKU-MUG", result.Message);
        Assert.Equal(1, store.GetRequired("SKU-MUG").QuantityOnHand);
    }

    [Fact]
    public void EmptyOrderIsRejected()
    {
        OrderProcessor processor = CreateProcessor(mugs: 5, tea: 5);
        var order = new Order
        {
            OrderId = "ORD-3",
            Customer = new Customer("CUST-03", "Fabrikam Foods", "Standard"),
            Lines = []
        };

        ProcessedOrder result = processor.Process(order);

        Assert.Equal(OrderStatus.Rejected, result.Status);
        Assert.Contains("no lines", result.Message);
    }

    [Fact]
    public void ReportSumsCompletedRevenueOnly()
    {
        var completed = new ProcessedOrder("ORD-1", "Northwind Retail", OrderStatus.Completed, 25m, 2.50m, 1.80m, 24.30m, "Completed");
        var rejected = new ProcessedOrder("ORD-2", "Contoso Cafe", OrderStatus.Rejected, 16m, 0, 0, 0, "Rejected");

        Assert.Equal(24.30m, OrderReport.Revenue([completed, rejected]));
        Assert.Single(OrderReport.Completed([completed, rejected]));
    }

    [Fact]
    public async Task ProcessAsyncCompletesValidOrder()
    {
        OrderProcessor processor = CreateProcessor(mugs: 5, tea: 5);
        Order order = CreateOrder("ORD-4", "Standard", new OrderLine("SKU-MUG", 1, 8.00m));

        ProcessedOrder result = await processor.ProcessAsync(order);

        Assert.Equal(OrderStatus.Completed, result.Status);
        Assert.Equal(8.64m, result.Total);
    }

    private static OrderProcessor CreateProcessor(int mugs, int tea) =>
        new(new OrderValidator(), CreateStore(mugs, tea), new PricingService());

    private static InMemoryInventoryStore CreateStore(int mugs, int tea) =>
        new(
        [
            new InventoryItem { Sku = "SKU-TEA", Name = "Assam Tea 250g", QuantityOnHand = tea },
            new InventoryItem { Sku = "SKU-MUG", Name = "Ceramic Mug", QuantityOnHand = mugs }
        ]);

    private static Order CreateOrder(string orderId, string tier, params OrderLine[] lines) => new()
    {
        OrderId = orderId,
        Customer = new Customer("CUST-01", "Northwind Retail", tier),
        Lines = lines
    };
}
