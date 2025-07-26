using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum TrackingBookStatus
    {
        Draft = 1, // Nháp
        Active = 2, // Đang hoạt động
        Inactive = 3, // Không hoạt động
        Completed = 4, // Đã hoàn thành
        Archived = 5, // Đã lưu trữ
        Canceled = 6 // Đã hủy
    }

}
