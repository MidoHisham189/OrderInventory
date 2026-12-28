using OrderInventory.Domain.Common;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Inventory.Events
{
    public sealed record StockReservationFailedEvent(
        OrderId OrderId,
        ProductId ProductId,
        string Reason) : IDomainEvent
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public DateTime OccuredOnUtc { get; } = DateTime.UtcNow;

    }
}
