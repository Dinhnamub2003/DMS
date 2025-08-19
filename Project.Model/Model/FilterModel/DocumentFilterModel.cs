using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.FilterModel
{
    public class DocumentFilterModel
    {
        public string? Summary { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageIndex { get; set; } = 1;
        public UrgencyLevel? Urgency { get; set; }
        public int PageSize { get; set; } = 10;
        public int? Category { get; set; }
        public DocumentStatus? Status { get; set; }
        public DocumentType? Type { get; set; }
        public int? CreatedBy { get; set; }
    }
}
