using OrderInventory.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Commands.PlaceOrder
{
    public sealed record PlaceOrderItemRequest(Guid ProductId, int Quantity, decimal UnitPrice);

    public sealed record PlaceOrderCommand(
        Guid CustomerId,
        IReadOnlyCollection<PlaceOrderItemRequest> Items) : ICommand<Guid>;
}
