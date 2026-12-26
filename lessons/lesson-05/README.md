# Lesson 05 — Delegates, events, lambdas, LINQ

## 1. Business scenario

Operations wants a live console event when each order finishes, plus a revenue total that ignores rejected orders.

## 2. Learning objectives

- Subscribe to `OrderProcessed`
- Use lambdas for event handlers
- Write LINQ queries for completed revenue and units by SKU

## 3. Concept explanation

A delegate is a type-safe method pointer. An event is a delegate that outsiders can subscribe to but not invoke. `OrderProcessor.OrderProcessed` notifies the CLI after each order.

A lambda is an inline method: `(_, result) => Console.WriteLine(...)`.

LINQ queries collections without manual loops. `OrderReport.Revenue` filters completed orders and sums totals. `UnitsBySku` groups lines by SKU.

Python comparison uses a listener list and dictionary aggregation. The business result is the same.

Use LINQ for readable in-memory queries. Avoid LINQ when a hot path needs a carefully measured loop; measure first.

## 4. Flow

Order completes → event fires → CLI prints `EVENT ORD-1001 Completed 32.08` → report prints revenue `45.58`.

## 5–8

Run Lab 02 and match the EVENT lines and `Units by SKU`.

## 9

If revenue is `0.00`, rejected orders were included incorrectly or pricing failed.

## 10–12

Exercises: print only rejected events; compute average completed order value. Interview: why is an event safer than a public delegate field? Callers can subscribe, but they cannot raise the event.
