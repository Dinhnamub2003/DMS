// Project.Shared.Common/Enums/NotificationType.cs (Tạo thư mục Enums nếu chưa có)
namespace Project.Shared.Common.Enums
{
    public static class NotificationType
    {
        public const string DocumentUpdate = "DocumentUpdate";
        public const string PermissionGrant = "PermissionGrant";
        public const string PermissionRevoke = "PermissionRevoke";
        public const string PermissionExpired = "PermissionExpired";
        public const string RoleAssigned = "RoleAssigned";
        public const string SystemAlert = "SystemAlert";
        // Thêm các loại thông báo khác tùy theo nghiệp vụ
    }
}
