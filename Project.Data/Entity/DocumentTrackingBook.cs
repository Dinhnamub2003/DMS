using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class DocumentTrackingBook : EntityAuditBase<int>
    {
        public int DocumentId { get; set; }
        public int TrackingBookId { get; set; }
        public DateTimeOffset? PublishDate { get; set; }
        public DateTimeOffset? ArriveDate { get; set; }
        public int? NumberPage { get; set; }
        public string? Signer { get; set; }
        public string? Publisher { get; set; }
        public int? ArriveNumber { get; set; }
        public string? ValueReferenceNumber { get; set; }
        
        public int? ReferenceTemplateId { get; set; }
               
        public string? ReceiversInfor { get; set; }
        
        [ForeignKey("DocumentId")]
        public virtual Document? Document { get; set; }
        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook? TrackingBook { get; set; }

        // [ForeignKey("ReferenceTemplateId")]
        // public virtual ReferenceTemplate? ReferenceTemplate { get; set; }
    }
}
