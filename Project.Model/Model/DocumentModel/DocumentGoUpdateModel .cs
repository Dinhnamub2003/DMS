using Microsoft.AspNetCore.Http;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentGoUpdateModel :DocumentGoAddModel
    {
        public int Id { get; set; }
        public string? Summary { get; set; }
        public string? ProcessingContent { get; set; }

        public UrgencyLevel Urgency { get; set; }
        public SecurityLevel? Security { get; set; }

        public DateTime ProcessingEndDate { get; set; }

        public int CategoryId { get; set; }
        public int DeptId { get; set; }

        public int OrganizationId { get; set; }

        public List<IFormFile>? Files { get; set; }
        public List<IFormFile>? RelatedFiles { get; set; }

        public List<int>? FileUploadUpdate { get; set; } 
    }
}
