using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class DocumentProcess : EntityAuditBase<int>
    {
        [Required]
        public Project.Data.Enum.DocumentProcess Status { get; set; }
        public int? DocumentId { get; set; }
        public int? DocumentShareId { get; set; }
        public int UserId { get; set; }
        [ForeignKey("DocumentShareId")]
        public virtual DocumentShared? DocumentShare { get; set; }
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
    }
}
