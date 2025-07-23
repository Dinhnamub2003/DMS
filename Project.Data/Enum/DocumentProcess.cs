using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum DocumentProcess
    {
        [Display(Name = "Đã duyệt")]
        Accepted = 1,
        [Display(Name = "Hủy")]
        Rejected = 2,
        [Display(Name = "Đã ký")]
        Signed = 2,
        [Display(Name = "Đã gửi")]
        Sent = 3,
        [Display(Name = "Đã ban hành")]
        Promulgate = 4,
        [Display(Name = "Bản nháp")]
        Draft = 5,
        [Display(Name = "Đã gửi lại")]
        SendBack = 6,
    }
}
