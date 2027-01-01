using OrderInventory.Application.Common.Interfaces;
using OrderInventory.Application.Common.Results;
using OrderInventory.Application.Orders.Interfaces;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Commands.PlaceOrder
{
    public sealed class PlaceOrderCommandHandler : ICommandHandler<PlaceOrderCommand, Guid>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PlaceOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(PlaceOrderCommand command, CancellationToken cancellationToken = default)
        {
            var validation = PlaceOrderCommandValidator.Validate(command);
            if (validation.IsFailure)
                return Result.Failure<Guid>(validation.Error);

            var lineItems = command.Items.Select(i => (
                new ProductId(i.ProductId),
                i.Quantity,
                i.UnitPrice));

            var order = Order.Place(command.CustomerId, lineItems);

            await _orderRepository.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(order.Id.Value);
        }
    }
}
