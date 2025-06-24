using System;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class UserPermission : EntityAuditBase<int>
    {
        // Foreign Keys
        public int PermissionId { get; set; }
        public int UserId { get; set; }
        public int ProvideUser { get; set; }

        // Permission validity
        public DateTime FromDatetime { get; set; }
        public DateTime? ToDatetime { get; set; }
        public bool IsForever { get; set; }
        public bool IsExpired { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }

        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }

        [ForeignKey("ProvideUser")]
        public virtual AppUser ProvideUserNavigation { get; set; }

        // Helper method
        public bool IsValidNow()
        {
            if (IsExpired) return false;
            if (IsForever) return true;

            var now = DateTime.Now;
            return now >= FromDatetime && (ToDatetime == null || now <= ToDatetime);
        }
    }
}
