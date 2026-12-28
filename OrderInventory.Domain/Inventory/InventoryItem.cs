using OrderInventory.Domain.Common;
using OrderInventory.Domain.Inventory.Events;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Inventory
{
     public sealed class InventoryItem : Entity<ProductId>, IAggregateRoot
    {
        public string Sku { get; private set; } = default!;
        public int AvailableQuantity { get; private set; }
        public int ReservedQuantity { get; private set; }

       

        public InventoryItem(ProductId productId, string sku, int initialQuantity)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new DomainException("SKU cannot be empty.");
            if (initialQuantity < 0)
                throw new DomainException("Initial stock quantity cannot be negative.");

            Id = productId;
            Sku = sku.Trim().ToUpperInvariant();
            AvailableQuantity = initialQuantity;
            ReservedQuantity = 0;
        }

        public bool TryReserve(OrderId orderId, int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Reservation quantity must be greater than zero.");

            if (AvailableQuantity < quantity)
            {
                AddDomainEvent(new StockReservationFailedEvent(
                    orderId,
                    Id,
                    $"Insufficient stock for SKU '{Sku}'. Requested: {quantity}, Available: {AvailableQuantity}."));
                return false;
            }

            AvailableQuantity -= quantity;
            ReservedQuantity += quantity;

            AddDomainEvent(new StockReservedEvent(orderId, Id, quantity));
            return true;
        }

        public void Restock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Restock quantity must be greater than zero.");

            AvailableQuantity += quantity;
        }
    }
}
