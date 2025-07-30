using Project.Data.Abstractions.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class SignDocument : EntityAuditBase<int>
    {
        public int DocumentId { get; set; }
        public int UserId { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
        [ForeignKey("CreatedBy")]
        public virtual AppUser User { get; set; }
    }
    
}
