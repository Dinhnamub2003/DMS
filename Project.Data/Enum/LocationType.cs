using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum LocationType
    {
        [Display(Name ="Ngoài nội bộ")]
        Go = 1,
        [Display(Name = "Trong nội bộ")]
        Arrive = 2
       
    }
}
