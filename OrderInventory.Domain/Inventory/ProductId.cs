using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Inventory
{
    public record struct ProductId(Guid Value)
    {
        public static ProductId New() => new(Guid.NewGuid());
        public static ProductId Empty => new(Guid.Empty);

    }
}
