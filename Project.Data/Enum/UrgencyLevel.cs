using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum UrgencyLevel
    {
        [Display(Name = "Thường")]
        Normal = 1,
        [Display(Name = "Nhanh")]
        Fast = 2,
        [Display(Name = "Hỏa tốc")]
        Urgent = 3 

    }

}
