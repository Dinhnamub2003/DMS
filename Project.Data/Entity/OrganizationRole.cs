using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class OrganizationRole : EntityAuditBase<int>
    {
        public int OrganizationId { get; set; }
        public int RoleId { get; set; }

        // Navigation Properties
        [ForeignKey("OrganizationId")]
        public virtual Organization Organization { get; set; }

        [ForeignKey("RoleId")]
        public virtual AppRole Role { get; set; }
    }
}
