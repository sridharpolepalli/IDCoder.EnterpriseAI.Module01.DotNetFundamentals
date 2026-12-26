# Lesson 02 — C# types, value types, reference types, stack and heap

## 1. Business scenario

An order line is a small immutable fact: SKU, quantity, price. An order is a larger object that changes status while it is processed. If those two shapes are stored the same way, quantity bugs and accidental shared mutation appear in billing.

## 2. Learning objectives

- Choose `readonly record struct` for order lines and `class` for orders
- Explain stack versus heap using Lab 01 output
- Avoid treating money as `double`

## 3. Concept explanation

### What is this concept?

A value type holds its data directly. A reference type holds a pointer to data on the heap. `int`, `decimal`, and `OrderLine` are value types. `Order`, `Customer`, and `List<string>` are reference types.

### Why was it introduced?

Order lines are copied often and should not change after capture. Orders have identity and status. The type system lets the compiler enforce that difference.

### What problem does it solve?

If two parts of the code share one mutable order line, a quantity edit in a report can change the invoice. A value-type line is copied. An order remains one shared object with a clear identity.

### How does it work internally?

Local value types usually live on the stack or inside the containing object. `new Order(...)` allocates on the heap. Assigning an `Order` copies the reference, not the object. Boxing an `int` moves it to a heap object, which Lab 01 prints.

### Enterprise use

DTOs, money, identifiers, and status enums are value-like. Aggregates such as Order and Customer are reference types.

### Alternatives

Python uses objects for almost everything. `int` is immutable, `list` is mutable. The comparison lab prints both.

### Advantages and limitations

Value types reduce accidental sharing. Large structs are expensive to copy. Mutable structs are a common bug; keep them readonly.

### Related concepts

Records, nullability, GC.

### When to use it

Use structs for small immutable values. Use classes for entities with identity.

### When to avoid it

Do not make a large `Order` a struct. Do not use `float` for currency.

## 4. Architecture

`OrderLine` is copied into `Order.Lines`. `OrderProcessor` mutates `Order.Status` on the shared order object.

## 5. Implementation

Read `OrderLine.cs` and `Order.cs` in the order-processing library. Confirm `LineTotal` is computed, not stored.

## 6. Language tabs

Use the viewer. .NET shows structs and classes. Python shows dataclasses and `Decimal`.

## 7. Execution

```powershell
dotnet run --project labs\lab-01-runtime\dotnet\RuntimeInspector.csproj
```

## 8. Expected results

```text
Value type int: True
Boxed int is still an object on the heap: System.Int32
```

## 9. Troubleshooting

If `OrderLine` is changed to a class, equality and copy behaviour change. Keep it a readonly record struct.

## 10–12

See [exercises.md](exercises.md). Interview: why is `decimal` preferred to `double` for `UnitPrice`? Because binary floating point cannot represent many currency values exactly.
