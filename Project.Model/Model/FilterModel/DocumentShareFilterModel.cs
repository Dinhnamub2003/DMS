using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.FilterModel
{
    public class DocumentShareFilterModel
    {
        public string? Summary { get; set; }          // Tìm theo tiêu đề, số hiệu,...
        public DateTime? FromDate { get; set; }       // Lọc theo ngày
        public DateTime? ToDate { get; set; }
        public int? Category { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public DocumentShareStatus Status { get; set; }
        public DocumentType DocumentType { get; set; }
        public int? CreatedBy { get; set; }
    }
}
