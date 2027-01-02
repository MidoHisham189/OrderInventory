using OrderInventory.Application.Common.Interfaces;
using OrderInventory.Application.Common.Results;
using OrderInventory.Application.Inventory.Interfaces;
using OrderInventory.Application.Inventory.Specifications;
using OrderInventory.Domain.Inventory;
using OrderId = OrderInventory.Domain.Orders.OrderId;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Inventory.Commands.ReserveStock
{
    public sealed class ReserveStockCommandHandler : ICommandHandler<ReserveStockCommand>
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReserveStockCommandHandler(IInventoryRepository inventoryRepository, IUnitOfWork unitOfWork)
        {
            _inventoryRepository = inventoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ReserveStockCommand command, CancellationToken cancellationToken = default)
        {
            var spec = new InventoryItemByProductIdSpec(new ProductId(command.ProductId));
            var item = await _inventoryRepository.FirstOrDefaultAsync(spec, cancellationToken);

            if (item is null)
                return Result.Failure(
                    Error.NotFound("Inventory.NotFound", $"Inventory item for product '{command.ProductId}' was not found."));

            var reserved = item.TryReserve(new OrderId(command.OrderId), command.Quantity);
            _inventoryRepository.Update(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return reserved
                ? Result.Success()
                : Result.Failure(Error.Conflict("Inventory.InsufficientStock", $"Insufficient stock for SKU '{item.Sku}'."));
        }
    }
}
