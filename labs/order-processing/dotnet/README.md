# Lab 02 — .NET (C#)

## File structure

```text
labs/order-processing/dotnet/
  samples/orders.json
  samples/inventory.json
  src/OrderProcessing/
  src/OrderProcessing.Cli/
  tests/OrderProcessing.Tests/
```

## Packages

The class library uses only the .NET 10 shared framework. Tests use xUnit 2.9.3.

## Execute

From the module repository root:

```powershell
dotnet test OrderProcessing.slnx
dotnet run --project labs\order-processing\dotnet\src\OrderProcessing.Cli\OrderProcessing.Cli.csproj
```

## Expected output

```text
EVENT ORD-1001 Completed 32.08
EVENT ORD-1002 Rejected 0.00
EVENT ORD-1003 Completed 13.50

Processed orders
ORD-1001 | Northwind Retail | Completed | subtotal 33.00 | discount 3.30 | tax 2.38 | total 32.08 | Completed
ORD-1002 | Contoso Cafe | Rejected | subtotal 16.00 | discount 0.00 | tax 0.00 | total 0.00 | SKU SKU-MUG requested 2, available 1.
ORD-1003 | Fabrikam Foods | Completed | subtotal 12.50 | discount 0.00 | tax 1.00 | total 13.50 | Completed

Completed revenue: 45.58
Units by SKU:
  SKU-MUG: 3
  SKU-TEA: 3
Audited:ProcessOrder
Receipts written to ...\labs\order-processing\dotnet\output\receipts.txt
```

## Verify

1. Five xUnit tests pass.
2. `output/receipts.txt` contains three lines.
3. ORD-1002 did not reduce mug stock below the rejection check; ORD-1001 already reserved one mug.

## Troubleshooting

See [TROUBLESHOOTING.md](../../../TROUBLESHOOTING.md).
