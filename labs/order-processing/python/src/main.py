from __future__ import annotations

import json
from decimal import Decimal
from pathlib import Path

from order_processing.models import Customer, InventoryItem, Order, OrderLine
from order_processing.processor import (
    InMemoryInventoryStore,
    OrderProcessor,
    OrderValidator,
    PricingService,
)


def load_orders(path: Path) -> list[Order]:
    documents = json.loads(path.read_text(encoding="utf-8"))
    orders: list[Order] = []
    for document in documents:
        orders.append(
            Order(
                order_id=document["orderId"],
                customer=Customer(
                    document["customerId"],
                    document["customerName"],
                    document.get("tier", "Standard"),
                ),
                lines=[
                    OrderLine(line["sku"], int(line["quantity"]), Decimal(str(line["unitPrice"])))
                    for line in document["lines"]
                ],
            )
        )
    return orders


def main() -> None:
    root = Path(__file__).resolve().parents[1]
    samples = root / "samples"
    output = root / "output"
    output.mkdir(exist_ok=True)

    orders = load_orders(samples / "orders.json")
    inventory_docs = json.loads((samples / "inventory.json").read_text(encoding="utf-8"))
    store = InMemoryInventoryStore(
        [
            InventoryItem(item["sku"], item["name"], int(item["quantityOnHand"]))
            for item in inventory_docs
        ]
    )
    processor = OrderProcessor(OrderValidator(), store, PricingService())
    processor.subscribe(
        lambda result: print(f"EVENT {result.order_id} {result.status.value} {result.total:.2f}")
    )

    results = [processor.process(order) for order in orders]

    print()
    print("Processed orders")
    for result in results:
        print(
            f"{result.order_id} | {result.customer_name} | {result.status.value} | "
            f"subtotal {result.subtotal:.2f} | discount {result.discount:.2f} | "
            f"tax {result.tax:.2f} | total {result.total:.2f} | {result.message}"
        )

    revenue = sum((result.total for result in results if result.status.value == "Completed"), Decimal("0"))
    print()
    print(f"Completed revenue: {revenue:.2f}")
    print("Units by SKU:")
    units: dict[str, int] = {}
    for order in orders:
        for line in order.lines:
            units[line.sku] = units.get(line.sku, 0) + line.quantity
    for sku in sorted(units):
        print(f"  {sku}: {units[sku]}")

    receipt_path = output / "receipts.txt"
    with receipt_path.open("w", encoding="utf-8") as handle:
        for result in results:
            handle.write(
                f"{result.order_id}|{result.customer_name}|{result.status.value}|{result.total:.2f}|{result.message}\n"
            )
    print(f"Receipts written to {receipt_path}")


if __name__ == "__main__":
    main()
