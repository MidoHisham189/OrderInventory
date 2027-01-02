using OrderInventory.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Inventory.Commands.ReserveStock
{
    public sealed record ReserveStockCommand(
      Guid OrderId,
      Guid ProductId,
      int Quantity) : ICommand;
}
