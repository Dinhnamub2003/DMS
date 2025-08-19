using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class TrackingBook : EntityAuditBase<int>
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [StringLength(255)]
        public TrackingBookStatus Status { get; set; }
        [Required]
        public TrackingBookType Type { get; set; }
        [Required]
        public int StartNumber { get; set; }
        [Required]
        public int DisplayOrderNumber { get; set; }
        public bool ResetBook { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        // Foreign Keys
        public int OrganizationId { get; set; }

        [ForeignKey("OrganizationId")]
        public virtual Organization Organization { get; set; }
        public virtual ICollection<DocumentTrackingBook> DocumentTrackingBooks { get; set; } = new List<DocumentTrackingBook>();
        public virtual ICollection<ReferenceTemplate> ReferenceTemplates { get; set; } = new List<ReferenceTemplate>();
        public virtual ICollection<Administrator> Administrators { get; set; } = new List<Administrator>();
        public virtual ICollection<Follower> Followers { get; set; } = new List<Follower>();
        public virtual ICollection<TrackingBookCategory> TrackingBookCategories { get; set; } = new List<TrackingBookCategory>();

        public virtual ICollection<TrackingBookNumber> TrackingBookNumbers { get; set; } = new List<TrackingBookNumber>();
    }
}
