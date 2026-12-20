using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderInventory.Domain.Common
{
    public interface IDomainEvent
    {
        Guid EventId { get; }
        DateTime OccuredOnUtc { get; }

    }
}
