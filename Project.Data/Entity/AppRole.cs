using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class AppRole : IdentityRole<int>, IAuditTable, ISoftDelete
    {
        [Required]
        [StringLength(500)]
        public override string Name { get; set; }

        [StringLength(500)]
        public string DisplayName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsCustom { get; set; } = false; // Mặc định là role hệ thống


        // Identity relationships (minimal, no UserRole)
        public virtual ICollection<IdentityRoleClaim<int>> Claims { get; set; }

        // Direct relationship with Users (NO UserRole table)
        public virtual ICollection<AppUser> Users { get; set; } = new List<AppUser>();

        // Custom relationships
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

        // IAuditTable implementation
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        // ISoftDelete implementation
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }

        public void Undo()
        {
            IsDeleted = false;
            DeleteAt = null;
        }

        // Helper methods
        [NotMapped]
        public int UserCount => Users?.Count ?? 0;

        [NotMapped]
        public int PermissionCount => RolePermissions?.Count ?? 0;
    }
}
