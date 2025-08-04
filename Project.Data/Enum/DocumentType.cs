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
        [Display(Name = "Văn bản đến")]
        IncommingDocument = 1,
        [Display(Name = "Văn bản đi")]
        OutgoingDocument = 2
    }

}
