using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Orders
{
    

    public record struct OrderId(Guid Value)
    {
        public static OrderId New() => new OrderId(Guid.NewGuid());
        public static OrderId Empty() => new OrderId(Guid.Empty);

    }
}
