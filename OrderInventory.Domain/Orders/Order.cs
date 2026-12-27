using OrderInventory.Domain.Common;
using OrderInventory.Domain.Orders.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Orders
{
    public sealed class Order : Entity<OrderId> , IAggregateRoot
    {
        private readonly List<OrderItem> _items = [];

        public Guid CustomerId { get; private set; }
        public OrderStatus Status { get; private set; }
        public string? FailureReason { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public decimal TotalAmount => _items.Sum(i => i.LineTotal);


        private Order(OrderId id, Guid customerId)
        {
            if (customerId == Guid.Empty)
                throw new DomainException("Customer ID cannot be empty.");

            Id = id;
            CustomerId = customerId;
            Status = OrderStatus.Pending;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public static Order Place(Guid customerId, IEnumerable<(ProductId ProductId, int Quantity, decimal UnitPrice)> lineItems)
        {
            var order = new Order(OrderId.New(), customerId);

            foreach (var (productId, quantity, unitPrice) in lineItems)
            {
                order.AddItem(productId, quantity, unitPrice);
            }

            if (order._items.Count == 0)
                throw new DomainException("An order must contain at least one item.");

            var eventItems = order._items
                .Select(i => new OrderPlacedItem(i.ProductId.Value, i.Quantity))
                .ToList();

            order.AddDomainEvent(new OrderPlacedEvent(order.Id, eventItems));
            return order;
        }

        private void AddItem(ProductId productId, int quantity, decimal unitPrice)
        {
            var existing = _items.FirstOrDefault(i => i.ProductId == productId);
            if (existing is not null)
            {
                existing.IncreaseQuantity(quantity);
                return;
            }

            _items.Add(new OrderItem(productId, quantity, unitPrice));
        }

        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException($"Cannot confirm order in '{Status}' status.");

            Status = OrderStatus.Confirmed;
        }

        public void Cancel(string reason)
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException($"Cannot cancel order in '{Status}' status.");

            Status = OrderStatus.Cancelled;
            FailureReason = string.IsNullOrWhiteSpace(reason) ? "Stock reservation failed." : reason;
        }
    }
}
