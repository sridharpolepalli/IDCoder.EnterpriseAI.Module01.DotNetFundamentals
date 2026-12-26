# Lesson 01 — .NET runtime, CLR, CTS, CLS, compilation

## 1. Business scenario

Northwind Retail will later host order APIs on servers that must run the same compiled library on a developer laptop and a production host. Before writing pricing rules, the team needs to know what actually executes when `OrderProcessor` runs.

## 2. Learning objectives

- Explain SDK, runtime, CLR, CTS, and CLS with the order library
- Trace C# → IL → JIT → machine code
- Run Lab 01 and read the runtime output

## 3. Concept explanation

### What is this concept?

.NET is the platform. The SDK compiles code. The runtime executes it. The CLR is the runtime engine: it loads assemblies, manages memory, enforces type safety, and calls the JIT compiler.

CTS defines the types every .NET language shares, such as `System.Int32` and `System.String`. CLS is the smaller public-API subset that other .NET languages can consume safely.

### Why was it introduced?

Enterprise systems mix C#, F#, and older libraries. Without a shared runtime and type system, `Order.Subtotal` in C# could not be consumed reliably by another .NET component.

### What problem does it solve?

It removes machine-specific compilation from the developer’s daily loop. You compile once to IL. Each machine’s runtime JITs that IL for its CPU.

### How does it work internally?

1. `csc` compiles `OrderProcessor.cs` to IL inside `OrderProcessing.dll`.
2. The host loads the DLL.
3. The CLR verifies the IL.
4. On first call, the JIT compiler emits machine code for `Process`.
5. Later calls reuse that machine code until the process exits.

### Where is it used?

Every ASP.NET Core order API, worker, and console importer in this LearnPath runs on the CLR.

### Alternatives

- Native AOT compiles ahead of time. Useful for fast startup, less flexible for some reflection scenarios.
- Python interprets or byte-compiles `.py` files. There is no CLR, CTS, or CLS.

### Advantages and limitations

Advantage: one library can run on Windows and Linux. Limitation: first-call JIT cost, and you must install a compatible runtime.

### Related concepts

Assemblies, NuGet, garbage collection, and target frameworks such as `net10.0`.

### When to use it

Always, for this LearnPath. Target `net10.0`.

### When to avoid it

Do not target a preview TFM in production labs. Do not assume a machine with only .NET 8 can run `net10.0`.

## 4. Architecture and execution flow

```mermaid
flowchart LR
  CS[OrderProcessor.cs] --> IL[OrderProcessing.dll IL]
  IL --> CLR[CLR loader]
  CLR --> JIT[JIT compiler]
  JIT --> CPU[Machine code]
```

## 5. Step-by-step implementation

Follow [Lab 01](../../labs/lab-01-runtime/README.md). Then open `labs/lab-01-runtime/dotnet/Program.cs` and match each printed line to the runtime idea above.

## 6. Language tabs

Open the viewer and select **.NET (C#)** or **Python**. Python has no CLR. The comparison shows CPython version and process details instead.

## 7. Execution instructions

```powershell
dotnet --version
dotnet run --project labs\lab-01-runtime\dotnet\RuntimeInspector.csproj
python labs\lab-01-runtime\python\inspect_runtime.py
```

## 8. Expected results

.NET prints `Framework: .NET 10.0.16` on the verified machine. Python prints `Implementation: CPython`.

## 9. Troubleshooting

If the framework line shows 8.x, the wrong runtime executed the app. Rebuild with the .NET 10 SDK.

## 10. Practical exercises

See [exercises.md](exercises.md).

## 11. Assignment

Record the SDK, runtime, and OS values from your machine in `notes/runtime.md`.

## 12. Interview preparation

**Q: What is the difference between the SDK and the runtime?**  
The SDK builds apps. The runtime executes them.

**Q: Why does .NET use IL?**  
IL is CPU-neutral. The local runtime JITs it for the current machine.
