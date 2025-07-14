using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Abstractions.Entities
{
    public interface IAuditTable
    {
        DateTimeOffset CreatedDate { get; set; }
        DateTimeOffset ModifiedDate { get; set; }
        int CreatedBy { get; set; }
        int ModifiedBy { get; set; }
    }
}
