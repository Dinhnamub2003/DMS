using Project.Data.Entity;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferViewModel
    {
        // Số ký hiệu (từ DocumentTrackingBook)
        public string? ValueReferenceNumber { get; set; }
        
        // Trích yếu (từ Document)
        public string? Summary { get; set; }
        
        // Đơn vị ban hành (từ DocumentTransfer)
        public int OrganizationSenderId { get; set; }
        public string? OrganizationSenderName { get; set; }

        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        // Ngày đến (từ DocumentTrackingBook)
        public DateTimeOffset? ArriveDate { get; set; }
        
        // Độ khẩn (từ Document)
        public UrgencyLevel UrgencyLevel { get; set; }

        public SecurityLevel SecurityLevel { get; set; }
        
        // Files (từ Document - FileUploads)
        public List<string> FilePaths { get; set; } = new List<string>();
        
        // Thông tin bổ sung
        public int TransferId { get; set; }
        public int DocumentId { get; set; }
        public int OrganizationId { get; set; }
        public DocumentTransferStatus Status { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
