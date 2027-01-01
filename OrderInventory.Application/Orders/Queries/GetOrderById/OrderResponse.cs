using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Queries.GetOrderById
{
    public sealed record OrderItemResponse(
       Guid ProductId,
       int Quantity,
       decimal UnitPrice,
       decimal LineTotal);

    public sealed record OrderResponse(
        Guid OrderId,
        Guid CustomerId,
        string Status,
        string? FailureReason,
        decimal TotalAmount,
        DateTime CreatedAtUtc,
        IReadOnlyCollection<OrderItemResponse> Items);
}
