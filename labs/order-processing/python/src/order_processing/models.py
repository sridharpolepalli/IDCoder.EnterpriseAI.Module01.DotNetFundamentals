from __future__ import annotations

from dataclasses import dataclass, field
from decimal import Decimal
from enum import Enum


class OrderStatus(str, Enum):
    RECEIVED = "Received"
    REJECTED = "Rejected"
    COMPLETED = "Completed"


@dataclass(frozen=True)
class Customer:
    customer_id: str
    name: str
    tier: str


@dataclass(frozen=True)
class OrderLine:
    sku: str
    quantity: int
    unit_price: Decimal

    @property
    def line_total(self) -> Decimal:
        return self.unit_price * self.quantity


@dataclass
class InventoryItem:
    sku: str
    name: str
    quantity_on_hand: int


@dataclass
class Order:
    order_id: str
    customer: Customer
    lines: list[OrderLine]
    status: OrderStatus = OrderStatus.RECEIVED

    @property
    def subtotal(self) -> Decimal:
        return sum((line.line_total for line in self.lines), Decimal("0"))


@dataclass(frozen=True)
class ProcessedOrder:
    order_id: str
    customer_name: str
    status: OrderStatus
    subtotal: Decimal
    discount: Decimal
    tax: Decimal
    total: Decimal
    message: str
