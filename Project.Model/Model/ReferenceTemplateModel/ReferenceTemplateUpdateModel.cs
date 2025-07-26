using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.ReferenceTemplateModel
{
    public class ReferenceTemplateUpdateModel
    {
        public NumberingType NumberingType { get; set; }
        public string TemplateReferenceNumber { get; set; }
    }
}
