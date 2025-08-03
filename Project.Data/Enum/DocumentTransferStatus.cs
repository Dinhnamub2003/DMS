using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum DocumentTransferStatus
    {
        [Display(Name = "Đang chờ")]
        Pending = 1,
        [Display(Name = "Đã duyệt")]
        Accepted = 2
    }
}
