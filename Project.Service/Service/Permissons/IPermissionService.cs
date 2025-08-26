using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Model.Model.CommonModel;
using Project.Shared.Common;

namespace Project.Service.Service.Permissons
{
    public interface IPermissionService
    {
        /// <summary>
        /// Gán quyền tạm thời cho user (chỉ Org_leader, Admin_org có thể thực hiện)
        /// </summary>
        Task<Result<bool>> GrantTemporaryPermissionAsync(int adminUserId, int targetUserId, int permissionId, DateTime toDatetime, string reason = null);

        /// <summary>
        /// Thu hồi quyền tạm thời của user
        /// </summary>
        Task<Result<bool>> RevokeTemporaryPermissionAsync(int adminUserId, int targetUserId, int permissionId);

        /// <summary>
        /// Lấy danh sách quyền tạm thời của user
        /// </summary>
        Task<Result<List<UserPermissionViewModel>>> GetUserTemporaryPermissionsAsync(int userId);

        /// <summary>
        /// Lấy danh sách quyền có thể gán cho user (quyền chưa có trong RolePermission)
        /// </summary>
        Task<Result<List<PermissionViewModel>>> GetAvailablePermissionsForUserAsync(int userId);

        /// <summary>
        /// Kiểm tra quyền admin có thể gán quyền cho user không
        /// </summary>
        Task<Result<bool>> CanGrantPermissionAsync(int adminUserId, int targetUserId, int permissionId);

        /// <summary>
        /// Lấy danh sách user permission sắp hết hạn
        /// </summary>
        Task<Result<List<UserPermissionViewModel>>> GetExpiringPermissionsAsync(int daysBeforeExpiry = 7);

        /// <summary>
        /// Gia hạn quyền tạm thời
        /// </summary>
        Task<Result<bool>> ExtendPermissionAsync(int adminUserId, int targetUserId, int permissionId, DateTime newToDatetime);

        /// <summary>
        /// Tự động đánh dấu quyền hết hạn
        /// </summary>
        Task<Result<int>> CleanupExpiredPermissionsAsync();

        /// <summary>
        /// Lấy lịch sử gán quyền của admin
        /// </summary>
        Task<Result<List<UserPermissionViewModel>>> GetPermissionHistoryByAdminAsync(int adminUserId);

        /// <summary>
        /// Lấy tất cả quyền tạm thời đang hoạt động
        /// </summary>
        Task<Result<List<UserPermissionViewModel>>> GetAllActiveTemporaryPermissionsAsync();

        /// <summary>
        /// Kiểm tra user có quyền cụ thể không
        /// </summary>
        Task<Result<bool>> HasPermissionAsync(int userId, string permissionCode);

        /// <summary>
        /// Lấy tất cả quyền của user
        /// </summary>
        Task<Result<List<PermissionViewModel>>> GetUserAllPermissionsAsync(int userId);

        /// <summary>
        /// Lấy quyền của user theo userId có phân trang
        /// </summary>
        Task<Result<PagingResponse<UserPermissionViewModel>>> GetUserPermissionsByUserIdPagedAsync(UserPermissionPagingRequest request);
    }

}
