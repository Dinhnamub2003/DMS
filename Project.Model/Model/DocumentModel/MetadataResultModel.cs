using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class MetadataResultModel
    {
        public string? Summary { get; set; }
        public string? SymbolNumber { get; set; }
        public DateTime? ProcessingEndDate { get; set; }
        public string Organization { get; set; }
    }
}
