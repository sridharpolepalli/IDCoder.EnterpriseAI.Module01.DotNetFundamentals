# Lab 02 — Python

## File structure

```text
labs/order-processing/python/
  samples/
  src/order_processing/
  src/main.py
  tests/test_processor.py
  requirements.txt
```

## Packages

`pytest==8.4.2`

## Execute

```powershell
cd labs\order-processing\python
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
pytest
python src\main.py
```

## Expected output

```text
EVENT ORD-1001 Completed 32.08
EVENT ORD-1002 Rejected 0.00
EVENT ORD-1003 Completed 13.50

Processed orders
ORD-1001 | Northwind Retail | Completed | subtotal 33.00 | discount 3.30 | tax 2.38 | total 32.08 | Completed
ORD-1002 | Contoso Cafe | Rejected | subtotal 16.00 | discount 0.00 | tax 0.00 | total 0.00 | SKU SKU-MUG requested 2, available 1.
ORD-1003 | Fabrikam Foods | Completed | subtotal 12.50 | discount 0.00 | tax 1.00 | total 13.50 | Completed

Completed revenue: 45.58
Units by SKU:
  SKU-MUG: 3
  SKU-TEA: 3
Receipts written to ...\labs\order-processing\python\output\receipts.txt
```

## Verify

Three pytest tests pass. Totals match the .NET track.

## Language notes

Python uses dataclasses, `Decimal`, and listener callbacks. It does not use C# interfaces, events, or attributes. The business outcome is the same.
