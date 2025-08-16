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
        [Display(Name = "Trình công văn")]
        Submit = 1,
        [Display(Name = "Gửi lại")]
        SendBack = 2,
        [Display(Name = "Ban hành")]
        Publish = 3
    }
}
