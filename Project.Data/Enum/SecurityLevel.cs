using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum SecurityLevel
    {
        [Display(Name = "Chưa xác định")]
        None = 0,
        [Display(Name = "Không độ mật")]
        Normal = 1,
        [Display(Name = "Mật")]
        Confidential = 3,
        [Display(Name = "Tuyệt mật")]
        Secret = 2
    }
}
