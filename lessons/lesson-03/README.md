# Lesson 03 — Garbage collection, IDisposable, deterministic cleanup

## 1. Business scenario

After nightly order processing, the warehouse exporter writes `receipts.txt`. If the file handle stays open, the finance share cannot read the file.

## 2. Learning objectives

- Explain when the GC collects heap objects
- Use `IDisposable` and `using` for file handles
- Contrast Python `with`

## 3. Concept explanation

The GC reclaims managed heap memory when objects are unreachable. It does not close files on a schedule you control. `ReceiptWriter` owns a `StreamWriter`, so it implements `IDisposable`. `using` calls `Dispose` even when writing fails.

GC is automatic. Disposal is deterministic. Use both: let the GC free memory, and dispose unmanaged or scarce resources immediately.

Python comparison: `with receipt_path.open()` closes the file at the end of the block.

Avoid relying on finalizers for file handles. Avoid disposing an object another component still needs.

## 4. Flow

```mermaid
flowchart LR
  Process[Process orders] --> Write[ReceiptWriter.Write]
  Write --> Dispose[using disposes StreamWriter]
  Dispose --> File[receipts.txt readable]
```

## 5–8. Implementation and execution

Run Lab 02. Confirm `labs/order-processing/dotnet/output/receipts.txt` exists and can be opened while the program has already exited.

Expected first line:

```text
ORD-1001|Northwind Retail|Completed|32.08|Completed
```

## 9. Troubleshooting

If the file is missing, the samples path was not found. If the file is empty, `Dispose` flushed nothing because `Write` was never called.

## 10–12

Exercises: add a second writer for rejects only; force an exception inside `using` and prove the file still closes. Interview: why is `using` preferred to calling `Dispose` manually? It still runs when an exception is thrown.
