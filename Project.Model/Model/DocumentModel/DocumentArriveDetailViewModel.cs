using DocumentFormat.OpenXml.ExtendedProperties;
using Project.Data.Enum;
using Project.Model.Model.FileUploadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentArriveDetailViewModel
    {
        public int STT { get; set; }
        public int? DocumentId { get; set; }
        public int? DepartmentId { get; set; }

        // Trích yếu (từ Document)
        public string? Summary { get; set; }

        // Số ký hiệu (từ DocumentTrackingBook)
        public string? SymbolNumber { get; set; }

        // Ngày ban hành (từ DocumentTrackingBook)
        public DateTimeOffset? PublishDate { get; set; }

        // Ngày soạn thảo (từ Document)
        public DateTimeOffset CreatedDate { get; set; }
        public SecurityLevel? Security { get; set; }

        public string? DepartmentName { get; set; }

        // Files (từ Document - FileUploads)
        public List<FileUploadViewModel> FileUploads { get; set; }

        public DocumentStatus? DocumentStatus { get; set; }
        public List<DocumentHistoryModel>? DocumentHistory { get; set; }
    }
}
