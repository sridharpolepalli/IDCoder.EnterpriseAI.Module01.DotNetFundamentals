using System.Text.Json;
using OrderProcessing.Audit;
using OrderProcessing.Contracts;
using OrderProcessing.IO;
using OrderProcessing.Models;
using OrderProcessing.Reporting;
using OrderProcessing.Services;

string sampleRoot = FindSampleRoot();
string ordersPath = Path.Combine(sampleRoot, "orders.json");
string inventoryPath = Path.Combine(sampleRoot, "inventory.json");
string receiptPath = Path.GetFullPath(Path.Combine(sampleRoot, "..", "output", "receipts.txt"));

JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

List<OrderDocument> orderDocuments = JsonSerializer.Deserialize<List<OrderDocument>>(File.ReadAllText(ordersPath), jsonOptions)
    ?? throw new InvalidOperationException("orders.json is empty.");
List<InventoryItem> inventory = JsonSerializer.Deserialize<List<InventoryItem>>(File.ReadAllText(inventoryPath), jsonOptions)
    ?? throw new InvalidOperationException("inventory.json is empty.");

IInventoryStore store = new InMemoryInventoryStore(inventory);
var processor = new OrderProcessor(new OrderValidator(), store, new PricingService());
processor.OrderProcessed += (_, result) =>
    Console.WriteLine($"EVENT {result.OrderId} {result.Status} {result.Total:0.00}");

List<Order> orders = orderDocuments.Select(document => document.ToOrder()).ToList();
List<ProcessedOrder> results = [];

foreach (Order order in orders)
{
    results.Add(await processor.ProcessAsync(order));
}

Console.WriteLine();
Console.WriteLine("Processed orders");
foreach (ProcessedOrder result in results)
{
    Console.WriteLine($"{result.OrderId} | {result.CustomerName} | {result.Status} | subtotal {result.Subtotal:0.00} | discount {result.Discount:0.00} | tax {result.Tax:0.00} | total {result.Total:0.00} | {result.Message}");
}

Console.WriteLine();
Console.WriteLine($"Completed revenue: {OrderReport.Revenue(results):0.00}");
Console.WriteLine("Units by SKU:");
foreach ((string sku, int quantity) in OrderReport.UnitsBySku(orders).OrderBy(pair => pair.Key))
{
    Console.WriteLine($"  {sku}: {quantity}");
}

Console.WriteLine(AuditedOrderProcessor.Describe());

using (var writer = new ReceiptWriter(Path.GetFullPath(receiptPath)))
{
    foreach (ProcessedOrder result in results)
    {
        writer.Write(result);
    }
}

Console.WriteLine($"Receipts written to {Path.GetFullPath(receiptPath)}");

static string FindSampleRoot()
{
    foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
    {
        DirectoryInfo? current = new(start);
        while (current is not null)
        {
            string direct = Path.Combine(current.FullName, "samples");
            if (File.Exists(Path.Combine(direct, "orders.json")))
            {
                return direct;
            }

            string nested = Path.Combine(current.FullName, "labs", "order-processing", "dotnet", "samples");
            if (File.Exists(Path.Combine(nested, "orders.json")))
            {
                return nested;
            }

            current = current.Parent;
        }
    }

    throw new DirectoryNotFoundException("Could not find samples/orders.json. Run the command from the Module 01 repository root.");
}

sealed class OrderDocument
{
    public string OrderId { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Tier { get; set; } = "Standard";
    public List<OrderLineDocument> Lines { get; set; } = [];

    public Order ToOrder() => new()
    {
        OrderId = OrderId,
        Customer = new Customer(CustomerId, CustomerName, Tier),
        Lines = Lines.Select(line => new OrderLine(line.Sku, line.Quantity, line.UnitPrice)).ToList()
    };
}

sealed class OrderLineDocument
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
