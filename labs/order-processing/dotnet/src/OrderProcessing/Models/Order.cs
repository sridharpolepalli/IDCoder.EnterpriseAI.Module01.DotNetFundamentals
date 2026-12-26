namespace OrderProcessing.Models;

public sealed class Order
{
    public required string OrderId { get; init; }
    public required Customer Customer { get; init; }
    public required IReadOnlyList<OrderLine> Lines { get; init; }
    public OrderStatus Status { get; set; } = OrderStatus.Received;
    public decimal Subtotal => Lines.Sum(line => line.LineTotal);
}
