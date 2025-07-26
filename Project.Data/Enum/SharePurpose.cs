using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum SharePurpose
    {
        [Display(Name = "Gửi yêu cầu xin ý kiến")]
        RequestFeedback = 0,
        [Display(Name = "Trình công văn")]
        Submit = 1,
        [Display(Name = "Trình ký")]
        SubmitForSign = 2,
        [Display(Name = "Chuyển xử lý")]
        Forward = 3,
        [Display(Name = "Gửi lại")]
        SendBack = 4,
        [Display(Name = "Ban hành")]
        Publish = 3,
    }
}
