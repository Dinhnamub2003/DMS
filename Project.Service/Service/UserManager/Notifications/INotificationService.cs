// Project.Service.Service.Notification/INotificationService.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Model.Model.NotificationModel;
using Project.Shared.Common;

namespace Project.Service.Service.UserManager.Notifications
{
    public interface INotificationService
    {
        /// <summary>
        /// Tạo một thông báo mới và gửi real-time đến người dùng.
        /// </summary>
        Task<Result<NotificationViewModel>> CreateNotificationAsync(
            int userId,
            string type,
            string message,
            int createdBy,
            int? relatedEntityId = null,
            string relatedEntityType = null,
            string link = null);

        /// <summary>
        /// Lấy danh sách các thông báo chưa đọc của người dùng.
        /// </summary>
        Task<Result<List<NotificationViewModel>>> GetUnreadNotificationsAsync(int userId);

        /// <summary>
        /// Lấy tất cả thông báo của người dùng (có phân trang nếu cần).
        /// </summary>
        Task<Result<List<NotificationViewModel>>> GetAllNotificationsAsync(int userId, int page = 1, int pageSize = 20);

        /// <summary>
        /// Đánh dấu một thông báo là đã đọc.
        /// </summary>
        Task<Result<bool>> MarkAsReadAsync(int notificationId, int userId);

        /// <summary>
        /// Đánh dấu tất cả thông báo của người dùng là đã đọc.
        /// </summary>
        Task<Result<bool>> MarkAllAsReadAsync(int userId);
    }
}
