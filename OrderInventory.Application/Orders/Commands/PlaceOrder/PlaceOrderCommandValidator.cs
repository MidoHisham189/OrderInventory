using OrderInventory.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Commands.PlaceOrder
{
    public static class PlaceOrderCommandValidator
    {
        public static Result Validate(PlaceOrderCommand command)
        {
            if (command.CustomerId == Guid.Empty)
                return Result.Failure(Error.Validation("Order.InvalidCustomer", "Customer ID is required."));

            if (command.Items is null || command.Items.Count == 0)
                return Result.Failure(Error.Validation("Order.EmptyItems", "At least one order item is required."));

            foreach (var item in command.Items)
            {
                if (item.ProductId == Guid.Empty)
                    return Result.Failure(Error.Validation("Order.InvalidProduct", "Product ID cannot be empty."));
                if (item.Quantity <= 0)
                    return Result.Failure(Error.Validation("Order.InvalidQuantity", "Quantity must be greater than zero."));
                if (item.UnitPrice < 0)
                    return Result.Failure(Error.Validation("Order.InvalidPrice", "Unit price cannot be negative."));
            }

            return Result.Success();
        }
    }
}
