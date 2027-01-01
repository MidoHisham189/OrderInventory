using OrderInventory.Application.Common.Interfaces;
using OrderInventory.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Application.Orders.Interfaces
{
    public interface IOrderRepository : IRepository<Order> 
    {
    }
}
