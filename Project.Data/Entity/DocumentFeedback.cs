using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class DocumentFeedback: EntityAuditBase<int>
    {

        [Required]
        public string Content { get; set; }
        [Required]
        public string CreatedByName { get; set; }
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
