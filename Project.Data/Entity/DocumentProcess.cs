using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class DocumentProcess : EntityAuditBase<int>
    {
        [Required]
        public Project.Data.Enum.DocumentProcess Status { get; set; }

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
