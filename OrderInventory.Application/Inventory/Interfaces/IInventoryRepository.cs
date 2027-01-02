using OrderInventory.Application.Common.Interfaces;
using OrderInventory.Domain.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Inventory.Interfaces
{
    public interface IInventoryRepository : IRepository<InventoryItem>
    {
    }
}
