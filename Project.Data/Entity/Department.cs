using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class Department : EntityAuditBase<int>
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public int Status { get; set; }

        // Foreign Key
        public int OrganizationId { get; set; }

        // Navigation Properties
        [ForeignKey("OrganizationId")]
        public virtual Organization Organization { get; set; }

        public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
        public virtual ICollection<AppUser> Users { get; set; } = new List<AppUser>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
