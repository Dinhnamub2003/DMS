using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentShareDetailModel
    {
        public string? SharedToUserNames { get; set; } 
        public DocumentShareStatus Status { get; set; }
        public string? History { get; set; }
        public string? ModifiedDate { get; set; }

        
    }
}
