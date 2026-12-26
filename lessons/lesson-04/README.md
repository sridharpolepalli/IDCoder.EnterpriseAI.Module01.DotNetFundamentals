# Lesson 04 — OOP, SOLID, interfaces, inheritance

## 1. Business scenario

Order processing needs validation, inventory, and pricing. If `OrderProcessor` constructs SQL, tax rules, and file IO itself, every warehouse change rewrites the processor.

## 2. Learning objectives

- Encapsulate order rules in classes
- Depend on `IInventoryStore`, `IOrderValidator`, and `IPricingService`
- Explain why the processor receives those dependencies through its constructor

## 3. Concept explanation

OOP models the business as objects with data and behaviour. SOLID keeps those objects replaceable.

In this library:

- `OrderValidator` only validates
- `PricingService` only prices
- `InMemoryInventoryStore` only stores stock
- `OrderProcessor` coordinates them

That is Single Responsibility. Constructor injection is Dependency Inversion: the processor depends on interfaces, not on a concrete database.

Manual construction inside `Process` would hide dependencies and make tests require real infrastructure. Module 02 will register the same interfaces in ASP.NET Core DI.

Inheritance is used sparingly: `OrderValidationException` derives from `OrderProcessingException`. Prefer composition for services.

Python comparison uses the same roles with classes, without C# interfaces. The processor still receives validator, inventory, and pricing objects.

Use interfaces at boundaries that will change: inventory, pricing, later payment. Do not create an interface for every class.

## 4. Flow

```mermaid
flowchart TD
  CLI --> Processor
  Processor --> Validator
  Processor --> Inventory
  Processor --> Pricing
```

## 5–8

Run Lab 02. Gold customer Northwind receives a 10% discount. Contoso is rejected because only one mug remains after the first order.

## 9

If every order is rejected with unknown SKU, inventory JSON was not loaded.

## 10–12

Exercises: add a `Silver` tier with 5% discount; replace `InMemoryInventoryStore` with a fake in a test. Interview: what problem does constructor injection solve? It makes dependencies explicit and replaceable.
