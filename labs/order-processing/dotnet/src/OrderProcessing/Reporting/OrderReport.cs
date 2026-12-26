using OrderProcessing.Models;

namespace OrderProcessing.Reporting;

public static class OrderReport
{
    public static IReadOnlyList<ProcessedOrder> Completed(IEnumerable<ProcessedOrder> orders) =>
        orders.Where(order => order.Status == OrderStatus.Completed)
            .OrderByDescending(order => order.Total)
            .ToList();

    public static decimal Revenue(IEnumerable<ProcessedOrder> orders) =>
        orders.Where(order => order.Status == OrderStatus.Completed).Sum(order => order.Total);

    public static IReadOnlyDictionary<string, int> UnitsBySku(IEnumerable<Order> orders) =>
        orders.SelectMany(order => order.Lines)
            .GroupBy(line => line.Sku, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Sum(line => line.Quantity), StringComparer.OrdinalIgnoreCase);
}
