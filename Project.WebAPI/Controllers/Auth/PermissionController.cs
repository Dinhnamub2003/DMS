using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Service.Service.Permissons;
using Project.Shared.Common;

namespace Project.WebAPI.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize] // Yêu cầu authentication
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;
        private readonly ILogger<PermissionController> _logger;



        public PermissionController(
            IPermissionService permissionService,
            ILogger<PermissionController> logger)
        {
            _permissionService = permissionService;
            _logger = logger;
        }

        /// <summary>
        /// Gán quyền tạm thời cho user
        /// </summary>
        /// <param name="request">Thông tin gán quyền</param>
        /// <returns>Kết quả gán quyền</returns>
        /// 
        //"ORG_LEADER", "ADMIN_ORG"

        [HttpPost("grant")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> GrantTemporaryPermission([FromBody] GrantPermissionRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Lấy admin user ID từ token
                var adminUserId = GetCurrentUserId();
                if (adminUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                var hasPermissionResult = await _permissionService.HasPermissionAsync(adminUserId, "ASSIGN_PERMISSION");
                if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = "Bạn không có quyền thực hiện chức năng này"
                    });
                }


                // Validate thời gian hết hạn
                if (!request.IsForever && (!request.ToDatetime.HasValue || request.ToDatetime <= DateTime.Now))
                {
                    return BadRequest("Thời gian hết hạn phải lớn hơn thời gian hiện tại.");
                }

                var toDatetime = request.IsForever ? DateTime.MaxValue : request.ToDatetime.Value;

                var result = await _permissionService.GrantTemporaryPermissionAsync(
                    adminUserId,
                    request.TargetUserId,
                    request.PermissionId,
                    toDatetime,
                    request.Reason);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Admin {AdminId} granted permission {PermissionId} to user {UserId}",
                        adminUserId, request.PermissionId, request.TargetUserId);
                    return Ok(new { success = true, message = "Gán quyền thành công." });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error granting permission");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi gán quyền." });
            }
        }

        /// <summary>
        /// Thu hồi quyền tạm thời của user
        /// </summary>
        /// <param name="targetUserId">ID của user cần thu hồi quyền</param>
        /// <param name="permissionId">ID của quyền cần thu hồi</param>
        /// <returns>Kết quả thu hồi quyền</returns>
        [HttpDelete("revoke/{targetUserId}/{permissionId}")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> RevokeTemporaryPermission(int targetUserId, int permissionId)
        {
            try
            {
                var adminUserId = GetCurrentUserId();
                if (adminUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }


                var hasPermissionResult = await _permissionService.HasPermissionAsync(adminUserId, "ASSIGN_PERMISSION");
                if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = "Bạn không có quyền thực hiện chức năng này"
                    });
                }

                var result = await _permissionService.RevokeTemporaryPermissionAsync(
                    adminUserId, targetUserId, permissionId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Admin {AdminId} revoked permission {PermissionId} from user {UserId}",
                        adminUserId, permissionId, targetUserId);
                    return Ok(new { success = true, message = "Thu hồi quyền thành công." });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking permission");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi thu hồi quyền." });
            }
        }

        /// <summary>
        /// Lấy danh sách quyền tạm thời của user
        /// </summary>
        /// <param name="userId">ID của user (optional, nếu không có thì lấy của user hiện tại)</param>
        /// <returns>Danh sách quyền tạm thời</returns>
        [HttpGet("user-permissions")]
        public async Task<IActionResult> GetUserTemporaryPermissions([FromQuery] int? userId = null)
        {
            try
            {
                var targetUserId = userId ?? GetCurrentUserId();
                if (targetUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                // Chỉ admin mới có thể xem quyền của user khác
                var currentUserId = GetCurrentUserId();
                if (userId.HasValue && userId != currentUserId && !IsCurrentUserAdmin())
                {
                    return Forbid("Bạn không có quyền xem quyền của user khác.");
                }

                //var result = await _permissionService.GetUserTemporaryPermissionsAsync(targetUserId);
                var result = await _permissionService.GetUserTemporaryPermissionsAsync(userId??0);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user temporary permissions");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy danh sách quyền." });
            }
        }

        /// <summary>
        /// Lấy danh sách quyền có thể gán cho user
        /// Nghĩa là đây là danh sách quyền mà user này không có
        /// </summary>
        /// <param name="userId">ID của user</param>
        /// <returns>Danh sách quyền có thể gán</returns>
        [HttpGet("available-permissions/{userId}")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> GetAvailablePermissionsForUser(int userId)
        {
            try
            {
                var result = await _permissionService.GetAvailablePermissionsForUserAsync(userId);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available permissions for user {UserId}", userId);
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy danh sách quyền có thể gán." });
            }
        }

        /// <summary>
        /// Kiểm tra quyền admin có thể gán quyền cho user không
        /// </summary>
        /// <param name="targetUserId">ID của user đích</param>
        /// <param name="permissionId">ID của quyền</param>
        /// <returns>Kết quả kiểm tra</returns>
        [HttpGet("can-grant/{targetUserId}/{permissionId}")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> CanGrantPermission(int targetUserId, int permissionId)
        {
            try
            {
                var adminUserId = GetCurrentUserId();
                if (adminUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                var result = await _permissionService.CanGrantPermissionAsync(adminUserId, targetUserId, permissionId);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, canGrant = result.Data });
                }

                return Ok(new { success = false, canGrant = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking grant permission capability");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi kiểm tra quyền gán." });
            }
        }

        /// <summary>
        /// Lấy danh sách quyền sắp hết hạn
        /// </summary>
        /// <param name="daysBeforeExpiry">Số ngày trước khi hết hạn (mặc định 7 ngày)</param>
        /// <returns>Danh sách quyền sắp hết hạn</returns>
        [HttpGet("expiring")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> GetExpiringPermissions([FromQuery] int daysBeforeExpiry = 7)
        {
            try
            {
                var result = await _permissionService.GetExpiringPermissionsAsync(daysBeforeExpiry);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expiring permissions");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy danh sách quyền sắp hết hạn." });
            }
        }

        /// <summary>
        /// Gia hạn quyền tạm thời
        /// </summary>
        /// <param name="request">Thông tin gia hạn quyền</param>
        /// <returns>Kết quả gia hạn</returns>
        [HttpPut("extend")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> ExtendPermission([FromBody] ExtendPermissionRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var adminUserId = GetCurrentUserId();
                if (adminUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }


                var hasPermissionResult = await _permissionService.HasPermissionAsync(adminUserId, "ASSIGN_PERMISSION");
                if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = "Bạn không có quyền thực hiện chức năng này"
                    });
                }

                // Validate thời gian gia hạn
                if (!request.MakeForever && (!request.NewToDatetime.HasValue || request.NewToDatetime <= DateTime.Now))
                {
                    return BadRequest("Thời gian gia hạn phải lớn hơn thời gian hiện tại.");
                }

                var newToDatetime = request.MakeForever ? DateTime.MaxValue : request.NewToDatetime.Value;

                var result = await _permissionService.ExtendPermissionAsync(
                    adminUserId, request.UserId, request.PermissionId, newToDatetime);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Admin {AdminId} extended permission {PermissionId} for user {UserId}",
                       adminUserId, request.PermissionId, request.UserId);
                    return Ok(new { success = true, message = "Gia hạn quyền thành công." });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extending permission");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi gia hạn quyền." });
            }
        }

        /// <summary>
        /// Tự động đánh dấu quyền hết hạn
        /// </summary>
        /// <returns>Số lượng quyền đã được đánh dấu hết hạn</returns>
        [HttpPost("cleanup-expired")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> CleanupExpiredPermissions()
        {
            try
            {
                var result = await _permissionService.CleanupExpiredPermissionsAsync();

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Cleaned up {Count} expired permissions", result.Data);
                    return Ok(new { success = true, cleanedCount = result.Data, message = $"Đã đánh dấu {result.Data} quyền hết hạn." });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired permissions");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi dọn dẹp quyền hết hạn." });
            }
        }

        /// <summary>
        /// Lấy lịch sử gán quyền của admin
        /// </summary>
        /// <param name="adminUserId">ID của admin (optional, nếu không có thì lấy của admin hiện tại)</param>
        /// <returns>Lịch sử gán quyền</returns>
        [HttpGet("history")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> GetPermissionHistoryByAdmin([FromQuery] int? adminUserId = null)
        {
            try
            {
                var targetAdminUserId = adminUserId ?? GetCurrentUserId();
                if (targetAdminUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                var result = await _permissionService.GetPermissionHistoryByAdminAsync(targetAdminUserId);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting permission history");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy lịch sử gán quyền." });
            }
        }

        /// <summary>
        /// Lấy tất cả quyền tạm thời đang hoạt động
        /// </summary>
        /// <returns>Danh sách quyền tạm thời đang hoạt động</returns>
        [HttpGet("active")]
        //[Authorize(Roles = "ORG_LEADER,ADMIN_ORG")]
        public async Task<IActionResult> GetAllActiveTemporaryPermissions()
        {
            try
            {
                var result = await _permissionService.GetAllActiveTemporaryPermissionsAsync();

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all active temporary permissions");
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy danh sách quyền đang hoạt động." });
            }
        }

        /// <summary>
        /// Kiểm tra user có quyền cụ thể không
        /// </summary>
        /// <param name="permissionCode">Mã quyền</param>
        /// <param name="userId">ID của user (optional, nếu không có thì kiểm tra user hiện tại)</param>
        /// <returns>Kết quả kiểm tra quyền</returns>
        [HttpGet("check/{permissionCode}")]
        public async Task<IActionResult> HasPermission(string permissionCode, [FromQuery] int? userId = null)
        {
            try
            {
                var targetUserId = userId ?? GetCurrentUserId();
                if (targetUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                // Chỉ admin mới có thể kiểm tra quyền của user khác
                var currentUserId = GetCurrentUserId();
                if (userId.HasValue && userId != currentUserId && !IsCurrentUserAdmin())
                {
                    return Forbid("Bạn không có quyền kiểm tra quyền của user khác.");
                }


                var result = await _permissionService.HasPermissionAsync(targetUserId, permissionCode);


                if (result.IsSuccess)
                {
                    return Ok(new { success = true, hasPermission = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission {PermissionCode} for user {UserId}", permissionCode, userId);
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi kiểm tra quyền." });
            }
        }

        /// <summary>
        /// Lấy tất cả quyền của user
        /// </summary>
        /// <param name="userId">ID của user (optional, nếu không có thì lấy của user hiện tại)</param>
        /// <returns>Danh sách tất cả quyền của user</returns>
        [HttpGet("user-all-permissions")]
        public async Task<IActionResult> GetUserAllPermissions([FromQuery] int? userId = null)
        {
            try
            {
                var targetUserId = userId ?? GetCurrentUserId();
                if (targetUserId == 0)
                {
                    return Unauthorized("Không thể xác định user hiện tại.");
                }

                var currentUserId = GetCurrentUserId();
                if (userId.HasValue && userId != currentUserId && !IsCurrentUserAdmin())
                {
                    return Forbid("Bạn không có quyền xem quyền của user khác.");
                }

                var result = await _permissionService.GetUserAllPermissionsAsync((int)userId);

                if (result.IsSuccess)
                {
                    return Ok(new { success = true, data = result.Data });
                }

                return BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all permissions for user {UserId}", userId);
                return StatusCode(500, new { success = false, message = "Lỗi hệ thống khi lấy danh sách quyền." });
            }
        }

        #region Private Helper Methods

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }


        private bool IsCurrentUserAdmin()
        {
            try
            {
                return User.IsInRole("ORG_LEADER") || User.IsInRole("ADMIN_ORG");
            }
            catch
            {
                return false;
            }
        }

        private string GetCurrentUserName()
        {
            try
            {
                return User.FindFirst("name")?.Value ?? User.FindFirst("username")?.Value ?? User.Identity?.Name ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

       
        private string GetCurrentUserEmail()
        {
            try
            {
                return User.FindFirst("email")?.Value ?? "";
            }
            catch
            {
                return "";
            }
        }

        #endregion
    }
}
