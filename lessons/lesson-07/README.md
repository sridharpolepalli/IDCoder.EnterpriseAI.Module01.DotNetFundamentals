# Lesson 07 — Async, parallel basics, reflection, attributes, performance

## 1. Business scenario

Inventory will later come from a database or HTTP service. The processor must wait without blocking a future API thread. Finance also wants a stable audit marker on the processor type.

## 2. Learning objectives

- Call `ProcessAsync` and `GetRequiredAsync`
- Read `AuditedAttribute` with reflection
- Know when parallelism helps an order batch

## 3. Concept explanation

`async`/`await` frees the thread while IO is outstanding. Module 01 inventory is in memory, so the async method completes quickly, but the call shape is ready for Module 03.

`Task.WhenAll` can process independent orders in parallel. Do not parallelise this sample yet: orders share inventory, and ORD-1002 depends on stock left after ORD-1001.

Reflection inspects metadata at runtime. `AuditedOrderProcessor.Describe` reads `[Audited("ProcessOrder")]` and prints `Audited:ProcessOrder`.

Performance fundamentals: measure, avoid extra allocations in tight loops, prefer dictionaries for SKU lookup, keep money as `decimal`.

Python comparison uses synchronous calls in Module 01. Async Python arrives with FastAPI in later modules.

## 4. Flow

CLI awaits `ProcessAsync` for each order in sequence, then prints the audit description.

## 5–8

Expected last lines include:

```text
Audited:ProcessOrder
Receipts written to ...\labs\order-processing\dotnet\output\receipts.txt
```

## 9

If the audit line is missing, the attribute or reflection lookup was removed.

## 10–12

Exercises: add cancellation to `ProcessAsync`; time the batch with `Stopwatch`. Interview: why not use `Task.Run` around CPU-light order validation in an ASP.NET request? It adds thread-pool work without overlapping IO.
