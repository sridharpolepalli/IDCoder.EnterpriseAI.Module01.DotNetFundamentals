from __future__ import annotations

from decimal import Decimal, ROUND_HALF_UP
from typing import Callable

from .models import InventoryItem, Order, OrderStatus, ProcessedOrder


class OrderProcessingError(Exception):
    pass


class OrderValidator:
    def validate(self, order: Order) -> None:
        if not order.order_id.strip():
            raise OrderProcessingError("OrderId is required.")
        if not order.lines:
            raise OrderProcessingError(f"Order {order.order_id} has no lines.")
        for line in order.lines:
            if not line.sku.strip():
                raise OrderProcessingError(f"Order {order.order_id} contains a blank SKU.")
            if line.quantity <= 0:
                raise OrderProcessingError(
                    f"Order {order.order_id} has a non-positive quantity for {line.sku}."
                )
            if line.unit_price < 0:
                raise OrderProcessingError(
                    f"Order {order.order_id} has a negative price for {line.sku}."
                )


class InMemoryInventoryStore:
    def __init__(self, items: list[InventoryItem]) -> None:
        self._items = {item.sku.upper(): item for item in items}

    def get_required(self, sku: str) -> InventoryItem:
        item = self._items.get(sku.upper())
        if item is None:
            raise OrderProcessingError(f"Unknown SKU {sku}.")
        return item

    def reserve(self, sku: str, quantity: int) -> None:
        item = self.get_required(sku)
        if item.quantity_on_hand < quantity:
            raise OrderProcessingError(
                f"SKU {sku} requested {quantity}, available {item.quantity_on_hand}."
            )
        item.quantity_on_hand -= quantity


class PricingService:
    tax_rate = Decimal("0.08")

    def price(self, order: Order) -> tuple[Decimal, Decimal, Decimal]:
        discount_rate = Decimal("0.10") if order.customer.tier.lower() == "gold" else Decimal("0")
        discount = (order.subtotal * discount_rate).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP)
        taxable = order.subtotal - discount
        tax = (taxable * self.tax_rate).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP)
        return discount, tax, taxable + tax


class OrderProcessor:
    def __init__(
        self,
        validator: OrderValidator,
        inventory: InMemoryInventoryStore,
        pricing: PricingService,
    ) -> None:
        self._validator = validator
        self._inventory = inventory
        self._pricing = pricing
        self._listeners: list[Callable[[ProcessedOrder], None]] = []

    def subscribe(self, listener: Callable[[ProcessedOrder], None]) -> None:
        self._listeners.append(listener)

    def process(self, order: Order) -> ProcessedOrder:
        try:
            self._validator.validate(order)
            for line in order.lines:
                item = self._inventory.get_required(line.sku)
                if item.quantity_on_hand < line.quantity:
                    raise OrderProcessingError(
                        f"SKU {line.sku} requested {line.quantity}, available {item.quantity_on_hand}."
                    )
            for line in order.lines:
                self._inventory.reserve(line.sku, line.quantity)

            discount, tax, total = self._pricing.price(order)
            order.status = OrderStatus.COMPLETED
            result = ProcessedOrder(
                order.order_id,
                order.customer.name,
                order.status,
                order.subtotal,
                discount,
                tax,
                total,
                "Completed",
            )
        except OrderProcessingError as ex:
            order.status = OrderStatus.REJECTED
            result = ProcessedOrder(
                order.order_id,
                order.customer.name,
                order.status,
                order.subtotal,
                Decimal("0"),
                Decimal("0"),
                Decimal("0"),
                str(ex),
            )

        for listener in self._listeners:
            listener(result)
        return result
