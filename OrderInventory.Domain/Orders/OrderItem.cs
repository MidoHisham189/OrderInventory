using OrderInventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Orders
{
    public sealed class OrderItem : Entity<Guid>
    {
        public ProductId ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        public decimal LineTotal => Quantity * UnitPrice;

       
        internal OrderItem(ProductId productId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new DomainException("Order item quantity must be greater than zero.");
            if (unitPrice < 0)
                throw new DomainException("Unit price cannot be negative.");

            Id = Guid.NewGuid();
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        internal void IncreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new DomainException("Quantity increase must be greater than zero.");

            Quantity += amount;
        }
    }
}
