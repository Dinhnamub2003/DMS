using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class RolePermission : EntityAuditBase<int>
    {
        [Required]
        [StringLength(500)]
        public string RoleName { get; set; }

        [Required]
        [StringLength(500)]
        public string PermissionName { get; set; }

        // Foreign Keys
        public int RoleId { get; set; }
        public int PermissionId { get; set; }

        // Navigation Properties
        [ForeignKey("RoleId")]
        public virtual AppRole Role { get; set; }

        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }
}
