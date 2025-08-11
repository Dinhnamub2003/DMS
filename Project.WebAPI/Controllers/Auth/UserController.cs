using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.UserModel;
using Project.Service.Service.UserManager;
using System;
using System.Linq; // Thêm để sử dụng SelectMany và Select
using System.Security.Claims;
using System.Threading.Tasks;

namespace Project.WebAPI.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger; // Khai báo ILogger

        public UserController(IUserService userService, ILogger<UserController> logger) // Inject ILogger
        {
            _userService = userService;
            _logger = logger; // Gán ILogger
        }
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        /// <summary>
        /// Lấy thông tin user theo ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Thông tin user</returns>
        [HttpGet("/get-user")]
        public async Task<IActionResult> GetCurrentUserById()
        {
            try
            {
                _logger.LogInformation("Request received to get user by ID: {UserId}", UserId); // Log request
                var result = await _userService.GetCurentUserByIdAsync(UserId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved user with ID: {UserId}", UserId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        message = "Lấy thông tin user thành công"
                    });
                }

                _logger.LogWarning("User with ID: {UserId} not found. Error: {Error}", UserId, result.Error); // Log cảnh báo nếu không tìm thấy
                return NotFound(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {UserId}", UserId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        [HttpGet("/get-user-by-id")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            try
            {
                _logger.LogInformation("Request received to get user by ID: {UserId}", userId); // Log request
                var result = await _userService.GetUserById(userId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved user with ID: {UserId}", userId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        message = "Lấy thông tin user thành công"
                    });
                }

                _logger.LogWarning("User with ID: {UserId} not found. Error: {Error}", UserId, result.Error); // Log cảnh báo nếu không tìm thấy
                return NotFound(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {UserId}", userId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả users
        /// </summary>
        /// <returns>Danh sách users</returns>
        [HttpGet("list-user")]
        public async Task<IActionResult> GetAllUsers(int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Request received to get all users."); // Log request
                var result = await _userService.GetAllUsersAsync(pageIndex,pageSize);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users.", result.Data?.Count ?? 0); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users thành công"
                    });
                }

                _logger.LogWarning("Failed to retrieve all users. Error: {Error}", result.Error); // Log cảnh báo nếu thất bại
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users."); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Lấy profile của user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Profile user</returns>
        [HttpGet("/get-profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                _logger.LogInformation("Request received to get profile for user ID: {UserId}", UserId); // Log request
                var result = await _userService.GetUserProfileAsync(UserId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved profile for user ID: {UserId}", UserId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        message = "Lấy profile thành công"
                    });
                }

                _logger.LogWarning("Profile for user ID: {UserId} not found. Error: {Error}", UserId, result.Error); // Log cảnh báo
                return NotFound(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for user ID: {UserId}", UserId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Cập nhật profile user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="profileModel">Dữ liệu profile cần cập nhật</param>
        /// <returns>Kết quả cập nhật</returns>
        [HttpPut("/update-profile")]
        public async Task<IActionResult> UpdateProfile( [FromBody] UserProfileUpdateModel profileModel)
        {
            try
            {
                _logger.LogInformation("Request received to update profile for user ID: {UserId}", UserId); // Log request
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Invalid model state for updating profile for user ID: {UserId}. Errors: {Errors}", UserId, string.Join("; ", errors)); // Log lỗi validation
                    return BadRequest(new
                    {
                        success = false,
                        message = "Dữ liệu không hợp lệ",
                        errors
                    });
                }

                var result = await _userService.UpdateProfileAsync(UserId, profileModel);

                if (result.IsSuccess)
                {   
                    _logger.LogInformation("Successfully updated profile for user ID: {UserId}", UserId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Cập nhật profile thành công"
                    });
                }

                _logger.LogWarning("Failed to update profile for user ID: {UserId}. Error: {Error}", UserId, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user ID: {UserId}", UserId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Cập nhật avatar user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="avatarFile">File avatar</param>
        /// <returns>Kết quả cập nhật</returns>
        [HttpPut("/update-avatar")]
        public async Task<IActionResult> UpdateAvatar( IFormFile avatarFile)
        {
            try
            {
                _logger.LogInformation("Request received to update avatar for user ID: {UserId}", UserId); // Log request
                if (avatarFile == null || avatarFile.Length == 0)
                {
                    _logger.LogWarning("No avatar file provided for user ID: {UserId}", UserId); // Log cảnh báo
                    return BadRequest(new
                    {
                        success = false,
                        message = "Vui lòng chọn file avatar"
                    });
                }

                var result = await _userService.UpdateAvatarAsync(UserId, avatarFile);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully updated avatar for user ID: {UserId}", UserId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Cập nhật avatar thành công"
                    });
                }

                _logger.LogWarning("Failed to update avatar for user ID: {UserId}. Error: {Error}", UserId, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating avatar for user ID: {UserId}", UserId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Xóa user (soft delete)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Kết quả xóa</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                _logger.LogInformation("Request received to delete user with ID: {UserId}", id); // Log request
                var result = await _userService.DeleteUserAsync(id);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully soft-deleted user with ID: {UserId}", id); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Xóa user thành công"
                    });
                }

                _logger.LogWarning("Failed to soft-delete user with ID: {UserId}. Error: {Error}", id, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft-deleting user with ID: {UserId}", id); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Khôi phục user đã xóa
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Kết quả khôi phục</returns>
        [HttpPut("{id}/restore")]
        public async Task<IActionResult> RestoreUser(int id)
        {
            try
            {
                _logger.LogInformation("Request received to restore user with ID: {UserId}", id); // Log request
                var result = await _userService.RestoreUserAsync(id);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully restored user with ID: {UserId}", id); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Khôi phục user thành công"
                    });
                }

                _logger.LogWarning("Failed to restore user with ID: {UserId}. Error: {Error}", id, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring user with ID: {UserId}", id); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách users theo organization
        /// </summary>
        /// <param name="organizationId">Organization ID</param>
        /// <returns>Danh sách users</returns>
        [HttpGet("organization/{organizationId}")]
        public async Task<IActionResult> GetUsersByOrganization(int organizationId)
        {
            try
            {
                _logger.LogInformation("Request received to get users by organization ID: {OrganizationId}", organizationId); // Log request
                var result = await _userService.GetUsersByOrganizationAsync(organizationId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users for organization ID: {OrganizationId}", result.Data?.Count ?? 0, organizationId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo organization thành công"
                    });
                }

                _logger.LogWarning("Failed to retrieve users for organization ID: {OrganizationId}. Error: {Error}", organizationId, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by organization ID: {OrganizationId}", organizationId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách users theo department
        /// </summary>
        /// <param name="departmentId">Department ID</param>
        /// <returns>Danh sách users</returns>
        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetUsersByDepartment(int departmentId)
        {
            try
            {
                _logger.LogInformation("Request received to get users by department ID: {DepartmentId}", departmentId); // Log request
                var result = await _userService.GetUsersByDepartmentAsync(departmentId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users for department ID: {DepartmentId}", result.Data?.Count ?? 0, departmentId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo department thành công"
                    });
                }

                _logger.LogWarning("Failed to retrieve users for department ID: {DepartmentId}. Error: {Error}", departmentId, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by department ID: {DepartmentId}", departmentId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách users theo role
        /// </summary>
        /// <param name="roleId">Role ID</param>
        /// <returns>Danh sách users</returns>
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetUsersByRole(int roleId)
        {
            try
            {
                _logger.LogInformation("Request received to get users by role ID: {RoleId}", roleId); // Log request
                var result = await _userService.GetUsersByRoleAsync(roleId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users for role ID: {RoleId}", result.Data?.Count ?? 0, roleId); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo role thành công"
                    });
                }

                _logger.LogWarning("Failed to retrieve users for role ID: {RoleId}. Error: {Error}", roleId, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by role ID: {RoleId}", roleId); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Thay đổi trạng thái user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="status">Trạng thái mới</param>
        /// <returns>Kết quả thay đổi</returns>
        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeUserStatus(int id, [FromBody] int status)
        {
            try
            {
                _logger.LogInformation("Request received to change status for user ID: {UserId} to status: {Status}", id, status); // Log request
                var result = await _userService.ChangeUserStatusAsync(id, status);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully changed status for user ID: {UserId} to status: {Status}", id, status); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Thay đổi trạng thái user thành công"
                    });
                }

                _logger.LogWarning("Failed to change status for user ID: {UserId} to status: {Status}. Error: {Error}", id, status, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing status for user ID: {UserId} to status: {Status}", id, status); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Gán role cho user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="roleId">Role ID</param>
        /// <returns>Kết quả gán role</returns>
        [HttpPut("{id}/assign-role")]
        public async Task<IActionResult> AssignRole(int id, [FromBody] int roleId)
        {
            try
            {
                _logger.LogInformation("Request received to assign role ID: {RoleId} to user ID: {UserId}", roleId, id); // Log request
                var result = await _userService.AssignRoleAsync(id, roleId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully assigned role ID: {RoleId} to user ID: {UserId}", roleId, id); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Gán role cho user thành công"
                    });
                }

                _logger.LogWarning("Failed to assign role ID: {RoleId} to user ID: {UserId}. Error: {Error}", roleId, id, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning role ID: {RoleId} to user ID: {UserId}", roleId, id); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Gán organization cho user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="organizationId">Organization ID</param>
        /// <returns>Kết quả gán organization</returns>
        [HttpPut("{id}/assign-organization")]
        public async Task<IActionResult> AssignOrganization(int id, [FromBody] int organizationId)
        {
            try
            {
                _logger.LogInformation("Request received to assign organization ID: {OrganizationId} to user ID: {UserId}", organizationId, id); // Log request
                var result = await _userService.AssignOrganizationAsync(id, organizationId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully assigned organization ID: {OrganizationId} to user ID: {UserId}", organizationId, id); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Gán organization cho user thành công"
                    });
                }

                _logger.LogWarning("Failed to assign organization ID: {OrganizationId} to user ID: {UserId}. Error: {Error}", organizationId, id, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning organization ID: {OrganizationId} to user ID: {UserId}", organizationId, id); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Gán department cho user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="departmentId">Department ID</param>
        /// <returns>Kết quả gán department</returns>
        [HttpPut("{id}/assign-department")]
        public async Task<IActionResult> AssignDepartment(int id, [FromBody] int departmentId)
        {
            try
            {
                _logger.LogInformation("Request received to assign department ID: {DepartmentId} to user ID: {UserId}", departmentId, id); // Log request
                var result = await _userService.AssignDepartmentAsync(id, departmentId);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully assigned department ID: {DepartmentId} to user ID: {UserId}", departmentId, id); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        message = "Gán department cho user thành công"
                    });
                }

                _logger.LogWarning("Failed to assign department ID: {DepartmentId} to user ID: {UserId}. Error: {Error}", departmentId, id, result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning department ID: {DepartmentId} to user ID: {UserId}", departmentId, id); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }
        [HttpGet("get-list-user-send-feedback")]
        public async Task<IActionResult> GetListUserSendFeedback(int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Request received to get list of users who sent feedback."); // Log request
                var result = await _userService.GetAllUsersForSendFeedbackAsync(pageIndex, pageSize);
                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users who sent feedback.", result.Data?.Count ?? 0); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Get list user successful!"
                    });
                }
                _logger.LogWarning("Failed to retrieve users who sent feedback. Error: {Error}", result.Error); // Log cảnh báo nếu thất bại
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting list of users who sent feedback."); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }

        [HttpGet("get-list-user-by-list-userId")]
        public async Task<IActionResult> GetUserByListUserId([FromQuery] List<int> userId, int organizationId)
        {
            try
            {
                _logger.LogInformation("Request received to get users by list of user IDs: {UserIds}", string.Join(", ", userId)); // Log request
                var result = await _userService.GetUserByListUserId(userId, organizationId);
                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully retrieved {Count} users for provided user IDs.", result.Data?.Count ?? 0); // Log thành công
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo ID thành công"
                    });
                }
                _logger.LogWarning("Failed to retrieve users for provided user IDs. Error: {Error}", result.Error); // Log cảnh báo
                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by list of user IDs: {UserIds}", string.Join(", ", userId)); // Log lỗi exception
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }
    }
}
