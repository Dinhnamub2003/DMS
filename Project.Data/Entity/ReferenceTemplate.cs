using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class ReferenceTemplate : EntityAuditBase<int>
    {
        [Required]
        [StringLength(255)]
        public string TemplateReferenceNumber { get; set; }

        [Required]
        public NumberingType NumberingType { get; set; }

        [Required]
        [StringLength(255)]
        public string ValueReferenceNumber { get; set; }
        // Foreign Keys
        public int TrackingBookId { get; set; }

        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }
    }
}
