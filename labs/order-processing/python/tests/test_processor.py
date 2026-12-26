from decimal import Decimal

from order_processing.models import Customer, InventoryItem, Order, OrderLine, OrderStatus
from order_processing.processor import (
    InMemoryInventoryStore,
    OrderProcessor,
    OrderValidator,
    PricingService,
)


def create_processor(mugs: int, tea: int) -> tuple[OrderProcessor, InMemoryInventoryStore]:
    store = InMemoryInventoryStore(
        [
            InventoryItem("SKU-TEA", "Assam Tea 250g", tea),
            InventoryItem("SKU-MUG", "Ceramic Mug", mugs),
        ]
    )
    return OrderProcessor(OrderValidator(), store, PricingService()), store


def create_order(order_id: str, tier: str, *lines: OrderLine) -> Order:
    return Order(order_id, Customer("CUST-01", "Northwind Retail", tier), list(lines))


def test_gold_customer_receives_discount_and_tax() -> None:
    processor, _ = create_processor(mugs=5, tea=5)
    result = processor.process(create_order("ORD-1", "Gold", OrderLine("SKU-TEA", 2, Decimal("12.50"))))

    assert result.status == OrderStatus.COMPLETED
    assert result.subtotal == Decimal("25.00")
    assert result.discount == Decimal("2.50")
    assert result.tax == Decimal("1.80")
    assert result.total == Decimal("24.30")


def test_insufficient_inventory_rejects_without_reserving() -> None:
    processor, store = create_processor(mugs=1, tea=5)
    result = processor.process(create_order("ORD-2", "Standard", OrderLine("SKU-MUG", 2, Decimal("8.00"))))

    assert result.status == OrderStatus.REJECTED
    assert "SKU-MUG" in result.message
    assert store.get_required("SKU-MUG").quantity_on_hand == 1


def test_empty_order_is_rejected() -> None:
    processor, _ = create_processor(mugs=5, tea=5)
    result = processor.process(Order("ORD-3", Customer("CUST-03", "Fabrikam Foods", "Standard"), []))

    assert result.status == OrderStatus.REJECTED
    assert "no lines" in result.message
