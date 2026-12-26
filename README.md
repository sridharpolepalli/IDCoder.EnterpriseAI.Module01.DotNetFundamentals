# Module 01 — Modern C# and .NET Fundamentals

Build the order-processing core of the Enterprise AI Operations Platform.

Northwind Retail, Contoso Cafe, and Fabrikam Foods send daily orders for tea and mugs. This module teaches the C# and .NET runtime ideas required to validate those orders, reserve inventory, price them, and reject unsafe requests.

## What you will run

| Lab | Purpose |
| --- | --- |
| [Lab 01 — Runtime inspection](labs/lab-01-runtime/README.md) | See the installed .NET runtime, value types, and reference types |
| [Lab 02 — Order processing](labs/order-processing/README.md) | Process sample orders in .NET and Python |

## Path

1. [Prerequisites](PREREQUISITES.md)
2. [Setup](SETUP.md)
3. [Lesson 01 — Runtime and compilation](lessons/lesson-01/README.md)
4. [Lesson 02 — Types and memory](lessons/lesson-02/README.md)
5. [Lesson 03 — GC and disposal](lessons/lesson-03/README.md)
6. [Lesson 04 — OOP and SOLID](lessons/lesson-04/README.md)
7. [Lesson 05 — Delegates, events, LINQ](lessons/lesson-05/README.md)
8. [Lesson 06 — Generics, collections, exceptions](lessons/lesson-06/README.md)
9. [Lesson 07 — Async, reflection, performance](lessons/lesson-07/README.md)
10. [Assessment](ASSESSMENT.md)

## Graphical tabs

```powershell
python -m http.server 8765
```

Open [http://localhost:8765/viewer/](http://localhost:8765/viewer/). Use the **.NET (C#)** and **Python** tabs. Only the selected language is shown.

## Verified result

```text
ORD-1001 | Northwind Retail | Completed | ... | total 32.08
ORD-1002 | Contoso Cafe | Rejected | ... | SKU SKU-MUG requested 2, available 1.
ORD-1003 | Fabrikam Foods | Completed | ... | total 13.50
Completed revenue: 45.58
```

## Verify everything

```powershell
.\scripts\verify\verify.ps1
```
