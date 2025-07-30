using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum InvitationStatus
    {
        /// <summary>
        /// Lời mời đang chờ phản hồi.
        /// </summary>
        Pending = 0,
        /// <summary>
        /// Lời mời đã được chấp nhận.
        /// </summary>
        Accepted = 1,
        /// <summary>
        /// Lời mời đã bị từ chối.
        /// </summary>
        Rejected = 2,
        /// <summary>
        /// Lời mời đã hết hạn.
        /// </summary>
        Expired = 3,
        /// <summary>
        /// Lời mời đã bị hủy bởi người gửi.
        /// </summary>
        Cancelled = 4
    }
}
