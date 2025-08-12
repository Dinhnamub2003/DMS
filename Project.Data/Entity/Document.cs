using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
  

    public class Document : EntityAuditBase<int>
    {
        [Required]
        public string Summary { get; set; }

        public UrgencyLevel Urgency { get; set; }
        public SecurityLevel Security { get; set; }
        public DocumentType Type { get; set; }

        public DateTime? ProcessingEndDate { get; set; }
        public string? ProcessingContent {  get; set; }  
        public int WorkflowId {  get; set; }    

        public DocumentStatus Status { get; set; }


        public LocationType Location  { get; set; }

        public string? SymbolNumber { get; set; }

        // Foreign Keys
        public int CategoryId { get; set; }
        public int DeptId { get; set; }
        public int OrganizationId { get; set; }
        public int? TrackingBookId { get; set; }

        // Navigation Properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("DeptId")]
        public virtual Department Department { get; set; }

        [ForeignKey("OrganizationId")]
        public virtual Organization Organization { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual AppUser User { get; set; }
        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook? TrackingBook { get; set; }

        public virtual ICollection<DocumentTrackingBook> DocumentTrackingBooks { get; set; } = new List<DocumentTrackingBook>();
        public virtual ICollection<DocumentProcess> DocumentProcesses { get; set; } = new List<DocumentProcess>();
        public virtual ICollection<DocumentFeedback> DocumentFeedbacks { get; set; } = new List<DocumentFeedback>();
        public virtual ICollection<DocumentHistory> DocumentHistories { get; set; } = new List<DocumentHistory>();

        public virtual ICollection<DocumentShared> DocumentShared { get; set; } = new List<DocumentShared>();
        public virtual ICollection<FileUpload> FileUploads { get; set; } = new List<FileUpload>();
    }
}
