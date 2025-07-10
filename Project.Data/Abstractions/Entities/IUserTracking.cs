using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Abstractions.Entities
{
    public interface IUserTracking
    {
        Guid CreatedBy { get; set; }
        Guid ModifiedBy { get; set; }
    }
}
