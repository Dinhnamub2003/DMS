using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum DocumentType
    {
        [Display(Name = "Văn bản mới")]
        NewDocument = 1,
        [Display(Name = "Văn bản thu hồi")]
        RecallDocument = 2
       
       NewDocument =1,
       RecallDocument =2
    }

}
