# Lab 01 — .NET (C#)

## Create or open

The project already exists at `labs/lab-01-runtime/dotnet`.

## Execute

From the module repository root:

```powershell
dotnet run --project labs\lab-01-runtime\dotnet\RuntimeInspector.csproj
```

## Expected output

```text
Northwind Retail runtime inspection
Framework: .NET 10.0.16
OS: Microsoft Windows 10.0.26300
Process architecture: X64
Runtime directory: C:\Program Files\dotnet\shared\Microsoft.NETCore.App\10.0.16\
Entry assembly: RuntimeInspector
Assembly location: ...\RuntimeInspector.dll
Value type int: True
Boxed int is still an object on the heap: System.Int32
Reference type List lives on the heap. Count=2
Nullable check before lookup: customer not loaded
```

OS and paths vary by machine. The framework line must start with `.NET 10`.

## Verify

`dotnet --list-runtimes` includes `Microsoft.NETCore.App 10.0`.
