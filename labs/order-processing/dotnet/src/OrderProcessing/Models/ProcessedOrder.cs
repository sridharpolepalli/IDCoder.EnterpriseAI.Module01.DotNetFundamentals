namespace OrderProcessing.Models;

public sealed record ProcessedOrder(
    string OrderId,
    string CustomerName,
    OrderStatus Status,
    decimal Subtotal,
    decimal Discount,
    decimal Tax,
    decimal Total,
    string Message);
