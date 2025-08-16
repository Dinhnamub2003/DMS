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
        public string? DocumentName { get; set; }
        public int? DocumentShareId { get; set; }
        public string UserName { get; set; } // CreatedBy
        public string?  TargetName { get; set; } // UserId
        public string? Request { get; set; }
        [ForeignKey("DocumentShareId")]
        public virtual DocumentShared? DocumentShare { get; set; }

    }
}
