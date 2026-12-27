using OrderInventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Orders.Events
{
    public sealed record OrderPlacedEvent(
        OrderId OrderId,
        IReadOnlyCollection<OrderPlacedItem> Items) : IDomainEvent
    {
        public Guid EventId { get; } = Guid.NewGuid();

        public DateTime OccuredOnUtc { get; } = DateTime.UtcNow;
    }
    

    public sealed record OrderPlacedItem(
        Guid ProductId,
        int Quantity
    );
}
