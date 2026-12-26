import platform
import sys
from pathlib import Path

print("Northwind Retail runtime inspection")
print(f"Python: {sys.version.split()[0]}")
print(f"Implementation: {platform.python_implementation()}")
print(f"OS: {platform.platform()}")
print(f"Executable: {sys.executable}")
print(f"Script: {Path(__file__).resolve()}")

quantity = 2
print(f"int identity example: quantity={quantity}, type={type(quantity).__name__}")

order_ids = ["ORD-1001", "ORD-1002"]
print(f"list is a mutable reference object. Count={len(order_ids)}")

missing_customer = None
print(f"None check before lookup: {missing_customer or 'customer not loaded'}")
