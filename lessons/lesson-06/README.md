# Lesson 06 — Generics, collections, exception handling

## 1. Business scenario

Inventory is looked up by SKU thousands of times a day. A missing SKU or short stock must reject one order without crashing the batch.

## 2. Learning objectives

- Use `Dictionary<string, InventoryItem>` and `List<Order>`
- Throw and catch domain exceptions
- Keep the batch running when one order fails

## 3. Concept explanation

Generics give type-safe collections: `List<ProcessedOrder>` cannot accidentally hold a `Customer`. `Dictionary` gives average O(1) SKU lookup.

Exceptions represent unexpected or invalid operations. `OrderProcessor` catches `OrderProcessingException`, marks the order rejected, and returns a result. The CLI continues with the next order.

Do not use exceptions for ordinary empty search results if a `TryGet` API is clearer. Do use them when continuing would corrupt inventory.

Python uses `dict`, `list`, and `try/except OrderProcessingError`.

## 4. Flow

Validate → lookup SKU → reject or reserve → catch domain error → continue batch.

## 5–8

ORD-1002 is rejected. ORD-1003 still completes. That is the required behaviour.

## 9

If the process crashes on ORD-1002, the processor is throwing past the catch block.

## 10–12

Exercises: add an unknown SKU order; add a test for blank order id. Interview: why catch the domain base exception rather than `Exception`? Unrelated failures such as disk errors should still surface.
