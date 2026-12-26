namespace OrderProcessing.Exceptions;

public class OrderProcessingException : Exception
{
    public OrderProcessingException(string message) : base(message)
    {
    }
}

public sealed class OrderValidationException : OrderProcessingException
{
    public OrderValidationException(string message) : base(message)
    {
    }
}

public sealed class InsufficientInventoryException : OrderProcessingException
{
    public InsufficientInventoryException(string sku, int requested, int available)
        : base($"SKU {sku} requested {requested}, available {available}.")
    {
        Sku = sku;
        Requested = requested;
        Available = available;
    }

    public string Sku { get; }
    public int Requested { get; }
    public int Available { get; }
}
