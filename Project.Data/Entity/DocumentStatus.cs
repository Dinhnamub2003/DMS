using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class DocumentStatus : EntityAuditBase<int>
    {
        [Required]
        public string Status { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int DocumentId { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }

        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
    }
}
