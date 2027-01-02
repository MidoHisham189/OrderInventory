using OrderInventory.Application.Common.Specifications;
using OrderInventory.Domain.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Inventory.Specifications
{
    public sealed class InventoryItemByProductIdSpec : BaseSpecification<InventoryItem>
    {
        public InventoryItemByProductIdSpec(ProductId productId)
            : base(item => item.Id == productId)
        {
        }
    }
}
