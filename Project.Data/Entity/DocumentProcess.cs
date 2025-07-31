using Project.Data.Abstractions.Entities;
using Project.Data.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Data.Entity
{
    public class DocumentProcess : EntityAuditBase<int>
    {
        [Required]
        public ProcessStatus Status { get; set; }
        public int? DocumentId { get; set; }
        public int? DocumentShareId { get; set; }
        [ForeignKey("DocumentShareId")]
        public virtual DocumentShared? DocumentShare { get; set; }
        [ForeignKey("CreatedBy")]
        public virtual AppUser User { get; set; }
    }
}
