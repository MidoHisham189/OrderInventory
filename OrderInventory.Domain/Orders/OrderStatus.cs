using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Orders
{
    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }
}
