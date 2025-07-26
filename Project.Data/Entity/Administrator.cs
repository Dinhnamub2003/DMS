using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class Administrator : EntityAuditBase<int>
    {
        // Foreign Keys
        public int UserId { get; set; }
        public int TrackingBookId { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }
    }
}
