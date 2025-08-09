using Project.Data.Abstractions.Entities;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class DocumentShared :EntityAuditBase<int>
    {
        public int? DocumentId { get; set; }

        public int UserId { get; set; }

        public DocumentShareStatus Status { get; set; } 

        public SharePurpose Purpose { get; set; }

        public bool IsViewable { get; set; } = true;

        public bool IsEditable { get; set; } = false;

        public bool IsDeletable { get; set; } = false;

        public string? Request { get; set; }

        // Navigation properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        public virtual ICollection<DocumentProcess> DocumentProcesses { get; set; } = new List<DocumentProcess>();

    }


}
