// Project.Data.Entity/Notification.cs
using System;
using Project.Data.Abstractions.Entities; // Giả định IAuditTable và ISoftDelete ở đây

namespace Project.Data.Entity
{
    public class Notification : IAuditTable, ISoftDelete
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Người nhận thông báo
        public string Type { get; set; } // Loại thông báo (ví dụ: "DocumentUpdate", "PermissionGrant")
        public string Message { get; set; } // Nội dung thông báo
        public bool IsRead { get; set; } // Đã đọc hay chưa
        public int? RelatedEntityId { get; set; } // ID của entity liên quan (ví dụ: DocumentId)
        public string RelatedEntityType { get; set; } // Loại entity liên quan (ví dụ: "Document", "UserPermission")
        public string Link { get; set; } // Đường dẫn liên quan đến thông báo (ví dụ: /documents/123)

        // Navigation Property
        public virtual AppUser User { get; set; }

        // IAuditTable
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        // ISoftDelete
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }

        public void Undo()
        {
            IsDeleted = false;
            DeleteAt = null;
        }
    }
}
