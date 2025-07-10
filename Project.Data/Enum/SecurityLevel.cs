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
        [Display(Name = "Không độ mật")]
        Normal = 1,
        [Display(Name = "Mật")]
        Confidential = 2,
        [Display(Name = "Tuyệt mật")]
        Secret = 3 
    }
}
