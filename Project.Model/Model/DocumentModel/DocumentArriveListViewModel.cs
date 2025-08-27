using Microsoft.Identity.Client;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentArriveListViewModel
    {
        public int STT { get; set; }
        public int? DocumentId { get; set; }
        public int? OrganizationSenderId { get; set; }

        // Trích yếu (từ Document)
        public string? Summary { get; set; }

        // Số ký hiệu (từ DocumentTrackingBook)
        public string? ValueReferenceNumber { get; set; }

        // Ngày ban hành (từ DocumentTrackingBook)
        public DateTimeOffset? PublishDate { get; set; }

        // Ngày soạn thảo (từ Document)
        public DateTimeOffset CreatedDate { get; set; }

        public string? OrganizationSenderName { get; set; }

        // Files (từ Document - FileUploads)
        public string? FilePaths { get; set; }
        public int? TransferId { get; set; }
        public UrgencyLevel? UrgencyLevel { get; set; }
        public SecurityLevel? SecurityLevel { get; set; }

        public DocumentStatus? DocumentStatus { get; set; }
    }
}
