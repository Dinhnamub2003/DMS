using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class TrackingBookCategory : EntityAuditBase<int>
    {
        // Foreign Keys
        public int CategoryId { get; set; }
        public int TrackingBookId { get; set; }
        public int CurrentNumber { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }
    }
}
