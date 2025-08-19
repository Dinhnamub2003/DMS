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
        public DateTime? PublishDate { get; set; }
        public DateTime? ArriveDate { get; set; }
        public int NumberVersion { get; set; }
        public int NumberPage { get; set; }
        public string Signer { get; set; }
        public string[]? Organizations { get; set; } = Array.Empty<string>();
       
        public string[]? Departments { get; set; } = Array.Empty<string>();
        public string[]? Receivers { get; set; } = Array.Empty<string>();
        public string ReferenceTemplate { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }

    }
}
