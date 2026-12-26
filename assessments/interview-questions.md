# Interview questions

## Conceptual

**What is the difference between CTS and CLS?**  
CTS is the full .NET type system. CLS is the public subset that other .NET languages can consume.

## Scenario

**A receipt file is locked after processing. What do you inspect first?**  
Whether the writer was disposed. In this module, `using` must wrap `ReceiptWriter`.

## Coding

**Write a LINQ query that returns rejected order ids.**  
`results.Where(order => order.Status == OrderStatus.Rejected).Select(order => order.OrderId)`

## Architecture

**Why does OrderProcessor depend on IInventoryStore?**  
Inventory will move from memory to a database in Module 03. The processor should not change when that happens.
