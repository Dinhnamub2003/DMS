using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum ProcessStatus
    {
        [Display(Name = "Trình lên")]
        Accepted = 1,
        [Display(Name = "Trả về")]
        Rejected = 2,
        [Display(Name = "Đã ký")]
        Signed = 3,
        [Display(Name = "Đã ban hành")]
        Publish = 4,
        [Display(Name = "Ủy quyền")]
        Assign = 5
    }
}
