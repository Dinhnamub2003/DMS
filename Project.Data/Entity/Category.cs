using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class Category : EntityAuditBase<int>
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(25)]
        public string Acronym { get; set; }

        public int Status { get; set; }

        // Foreign Keys
        public int DeptId { get; set; }
        public int? ParentCategoryId { get; set; }

        // Navigation Properties
        [ForeignKey("DeptId")]
        public virtual Department Department { get; set; }

        [ForeignKey("ParentCategoryId")]
        public virtual Category ParentCategory { get; set; }

        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual ICollection<TrackingBookCategory> TrackingBookCategories { get; set; } = new List<TrackingBookCategory>();
    }
}
