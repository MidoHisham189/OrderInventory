using OrderInventory.Application.Common.Interfaces;
using OrderInventory.Application.Common.Results;
using OrderInventory.Application.Orders.Interfaces;
using OrderInventory.Application.Orders.Specifications;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Queries.GetOrderById
{
    public sealed record GetOrderByIdQuery(Guid OrderId) : IQuery<OrderResponse>;

    public sealed class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderResponse>
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken = default)
        {
            var spec = new OrderByIdWithItemsSpec(new OrderId(query.OrderId), asNoTracking: true);
            var order = await _orderRepository.FirstOrDefaultAsync(spec, cancellationToken);

            if (order is null)
                return Result.Failure<OrderResponse>(
                    Error.NotFound("Order.NotFound", $"Order '{query.OrderId}' was not found."));

            var response = new OrderResponse(
                order.Id.Value,
                order.CustomerId,
                order.Status.ToString(),
                order.FailureReason,
                order.TotalAmount,
                order.CreatedAtUtc,
                order.Items.Select(i => new OrderItemResponse(
                    i.ProductId.Value,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal)).ToList());

            return Result.Success(response);
        }
    }
}
