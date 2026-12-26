using System.Reflection;
using System.Runtime.InteropServices;

Console.WriteLine("Northwind Retail runtime inspection");
Console.WriteLine($"Framework: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"OS: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Process architecture: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Runtime directory: {RuntimeEnvironment.GetRuntimeDirectory()}");

Assembly assembly = typeof(Program).Assembly;
Console.WriteLine($"Entry assembly: {assembly.GetName().Name}");
Console.WriteLine($"Assembly location: {assembly.Location}");

int quantity = 2;
object boxedQuantity = quantity;
Console.WriteLine($"Value type int: {quantity.GetType().IsValueType}");
Console.WriteLine($"Boxed int is still an object on the heap: {boxedQuantity.GetType().FullName}");

var orderIds = new List<string> { "ORD-1001", "ORD-1002" };
Console.WriteLine($"Reference type List lives on the heap. Count={orderIds.Count}");

string? missingCustomer = null;
Console.WriteLine($"Nullable check before lookup: {missingCustomer ?? "customer not loaded"}");
