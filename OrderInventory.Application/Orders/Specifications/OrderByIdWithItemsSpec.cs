using OrderInventory.Application.Common.Specifications;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Specifications
{
    public sealed class OrderByIdWithItemsSpec : BaseSpecification<Order>
    {
        public OrderByIdWithItemsSpec(OrderId orderId, bool asNoTracking = false)
            : base(o => o.Id == orderId)
        {
            AddInclude(o => o.Items);

            if (asNoTracking)
            {
                EnableAsNoTracking();
            }
        }
    }
}
