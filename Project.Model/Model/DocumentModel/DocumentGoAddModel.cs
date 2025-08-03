using Microsoft.AspNetCore.Http;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentGoAddModel
    {
 
        public string? Summary { get; set; }
        public string? ProcessingContent { get; set; }
    
        public UrgencyLevel Urgency { get; set; }

        public DateTime ProcessingEndDate { get; set; }

        public int CategoryId { get; set; }
        public int DeptId { get; set; }
        
        public int WorkflowId { get; set; }
        public int OrganizationId { get; set; }

        public List<IFormFile>? Files { get; set; }
        public List<IFormFile>? RelatedFiles { get; set; }
    }
}
