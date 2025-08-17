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
        [Display(Name = "đã trình công văn lên")]
        Accepted = 1,
        [Display(Name = "đã trả công văn về")]
        Rejected = 2,
        [Display(Name = "Đã ký công văn")]
        Signed = 3,
        [Display(Name = "Đã ban hành công văn")]
        Publish = 4,
        [Display(Name = "đã ủy quyền cho")]
        Assign = 5
    }
}
