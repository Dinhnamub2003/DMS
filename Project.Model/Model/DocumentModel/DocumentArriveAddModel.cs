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
    public class DocumentArriveAddModel
    {
        [Required]
        public string Summary { get; set; }
        public string? ProcessingContent { get; set; }
        public UrgencyLevel Urgency { get; set; }
        public SecurityLevel Security { get; set; }
        [Required]
        public DateTime? ProcessingEndDate { get; set; }
        [Required]
        public string SymbolNumber { get; set; }
        public DocumentType DocumentType { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public int DeptId { get; set; }
        [Required]
        public int OrganizationId { get; set; }
        [Required]
        public int CreatedBy { get; set; }
        [Required]
        public List<IFormFile> Files { get; set; }
        public List<IFormFile>? RelatedFiles { get; set; }

        public bool UseOcr { get; set; } = false;
    }
}
