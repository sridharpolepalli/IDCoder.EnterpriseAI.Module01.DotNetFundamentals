using OrderProcessing.Models;

namespace OrderProcessing.IO;

public sealed class ReceiptWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public ReceiptWriter(string path)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _writer = new StreamWriter(path, append: false);
    }

    public void Write(ProcessedOrder order)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.WriteLine($"{order.OrderId}|{order.CustomerName}|{order.Status}|{order.Total:0.00}|{order.Message}");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _writer.Dispose();
        _disposed = true;
    }
}
