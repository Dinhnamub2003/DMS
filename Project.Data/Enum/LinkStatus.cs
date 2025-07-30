using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum LinkStatus
    {
        /// <summary>
        /// Liên kết đang hoạt động.
        /// </summary>
        Active = 0,
        /// <summary>
        /// Liên kết không hoạt động (có thể tạm thời).
        /// </summary>
        Inactive = 1,
        /// <summary>
        /// Liên kết đã bị chấm dứt.
        /// </summary>
        Terminated = 2
    }
}
