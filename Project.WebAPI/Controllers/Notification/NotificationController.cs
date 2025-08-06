using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.NotificationModel;
using Project.Service.Service.Notifications;
using Project.Shared.Common; // Đảm bảo namespace này được import cho Result

namespace Project.WebAPI.Controllers.Notification
{
    [ApiController] // Đánh dấu đây là một API controller
    [Route("api/[controller]")] // Định nghĩa route cơ bản cho controller
    [Authorize] // Yêu cầu xác thực cho tất cả các endpoint trong controller này
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        // Helper để lấy UserId từ claims
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            // Log lỗi hoặc ném ngoại lệ nếu không thể lấy được userId
            _logger.LogError("Could not retrieve UserId from claims for current user.");
            throw new UnauthorizedAccessException("User ID not found or invalid.");
        }

        /// <summary>
        /// Lấy danh sách các thông báo chưa đọc của người dùng hiện tại.
        /// GET /api/Notification/unread
        /// </summary>
        /// <returns>Danh sách các thông báo chưa đọc.</returns>
        [HttpGet("unread")]
        [ProducesResponseType(typeof(List<NotificationViewModel>), 200)]
        [ProducesResponseType(401)] // Unauthorized
        [ProducesResponseType(500)] // Internal Server Error
        public async Task<IActionResult> GetUnreadNotifications()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _notificationService.GetUnreadNotificationsAsync(userId);

                if (result.IsSuccess)
                {
                    return Ok(result.Data);
                }
                return StatusCode(500, result.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread notifications for user.");
                return StatusCode(500, "An error occurred while retrieving unread notifications.");
            }
        }

        /// <summary>
        /// Lấy tất cả thông báo của người dùng hiện tại (có phân trang).
        /// GET /api/Notification
        /// GET /api/Notification?page=1&pageSize=20
        /// </summary>
        /// <param name="page">Số trang (mặc định là 1).</param>
        /// <param name="pageSize">Kích thước trang (mặc định là 20).</param>
        /// <returns>Danh sách các thông báo.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<NotificationViewModel>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAllNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _notificationService.GetAllNotificationsAsync(userId, page, pageSize);

                if (result.IsSuccess)
                {
                    return Ok(result.Data);
                }
                return StatusCode(500, result.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all notifications for user.");
                return StatusCode(500, "An error occurred while retrieving all notifications.");
            }
        }

        /// <summary>
        /// Đánh dấu một thông báo cụ thể là đã đọc.
        /// PUT /api/Notification/{notificationId}/mark-as-read
        /// </summary>
        /// <param name="notificationId">ID của thông báo cần đánh dấu.</param>
        /// <returns>Kết quả thao tác.</returns>
        [HttpPut("{notificationId}/mark-as-read")]
        [ProducesResponseType(200)] // OK
        [ProducesResponseType(400)] // Bad Request
        [ProducesResponseType(401)]
        [ProducesResponseType(404)] // Not Found
        [ProducesResponseType(500)]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _notificationService.MarkAsReadAsync(notificationId, userId);

                if (result.IsSuccess)
                {
                    if (result.Data) // Nếu thao tác thành công và dữ liệu trả về là true
                    {
                        return Ok(new { message = $"Notification {notificationId} marked as read." });
                    }
                    // Trường hợp thông báo không tìm thấy hoặc không thuộc về người dùng
                    return NotFound(result.Error);
                }
                return BadRequest(result.Error); // Lỗi nghiệp vụ khác
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read for user.", notificationId);
                return StatusCode(500, "An error occurred while marking notification as read.");
            }
        }

        /// <summary>
        /// Đánh dấu tất cả thông báo chưa đọc của người dùng hiện tại là đã đọc.
        /// PUT /api/Notification/mark-all-as-read
        /// </summary>
        /// <returns>Kết quả thao tác.</returns>
        [HttpPut("mark-all-as-read")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> MarkAllAsRead()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _notificationService.MarkAllAsReadAsync(userId);

                if (result.IsSuccess)
                {
                    return Ok(new { message = "All unread notifications marked as read." });
                }
                return StatusCode(500, result.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all notifications as read for user.");
                return StatusCode(500, "An error occurred while marking all notifications as read.");
            }
        }

    }
}