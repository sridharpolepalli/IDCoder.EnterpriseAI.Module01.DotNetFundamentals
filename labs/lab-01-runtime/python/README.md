# Lab 01 — Python

## Execute

```powershell
python labs\lab-01-runtime\python\inspect_runtime.py
```

## Expected output

```text
Northwind Retail runtime inspection
Python: 3.13.16
Implementation: CPython
OS: Windows-11-10.0.26300-SP0
Executable: ...\python.exe
Script: ...\inspect_runtime.py
int identity example: quantity=2, type=int
list is a mutable reference object. Count=2
None check before lookup: customer not loaded
```

Python version and paths vary. The implementation line should show CPython on the verified machine.

## Why this is not a CLR lab

Python has no CLR, CTS, or CLS. This track records the interpreter that will run the comparison order processor.
