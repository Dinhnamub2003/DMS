using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookListViewModel
    {
  

        
        // Trích yếu (từ Document)
        public string? Summary { get; set; }
        
        // Số ký hiệu (từ DocumentTrackingBook)
        public string? ValueReferenceNumber { get; set; }
        
        // Ngày ban hành (từ DocumentTrackingBook)
        public DateTimeOffset? PublishDate { get; set; }
        
        // Ngày soạn thảo (từ Document)
        public DateTimeOffset CreatedDate { get; set; }
        
        // Đơn vị soạn thảo (từ Document)
        public int OrganizationId { get; set; }
        public string? OrganizationName { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        // Files (từ Document - FileUploads)
        public List<string> FilePaths { get; set; } = new List<string>();
        
        // Thông tin bổ sung
        public int DocumentId { get; set; }
        public int TrackingBookId { get; set; }
        public string? Signer { get; set; }
        public int? NumberPage { get; set; }
        
        // Thông tin user tạo công văn
        public int CreatedBy { get; set; }

    }
}
