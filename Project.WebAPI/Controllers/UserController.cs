using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.UserManager;
using Project.Model.Model.UserModel;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;

namespace Project.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Lấy thông tin user theo ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Thông tin user</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var result = await _userService.GetUserByIdAsync(id);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        message = "Lấy thông tin user thành công"
                    });
                }

                return NotFound(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = await _userService.GetAllUsersAsync();

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            try
            {
                var result = await _userService.GetUserProfileAsync(id);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        message = "Lấy profile thành công"
                    });
                }

                return NotFound(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] UserProfileUpdateModel profileModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new
                    {
                        success = false,
                        message = "Dữ liệu không hợp lệ",
                        errors = errors
                    });
                }

                var result = await _userService.UpdateProfileAsync(id, profileModel);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Cập nhật profile thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
        [HttpPut("{id}/avatar")]
        public async Task<IActionResult> UpdateAvatar(int id, IFormFile avatarFile)
        {
            try
            {
                if (avatarFile == null || avatarFile.Length == 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Vui lòng chọn file avatar"
                    });
                }

                var result = await _userService.UpdateAvatarAsync(id, avatarFile);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Cập nhật avatar thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.DeleteUserAsync(id);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Xóa user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.RestoreUserAsync(id);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Khôi phục user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.GetUsersByOrganizationAsync(organizationId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo organization thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.GetUsersByDepartmentAsync(departmentId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo department thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.GetUsersByRoleAsync(roleId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        data = result.Data,
                        count = result.Data?.Count ?? 0,
                        message = "Lấy danh sách users theo role thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.ChangeUserStatusAsync(id, status);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Thay đổi trạng thái user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.AssignRoleAsync(id, roleId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Gán role cho user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.AssignOrganizationAsync(id, organizationId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Gán organization cho user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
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
                var result = await _userService.AssignDepartmentAsync(id, departmentId);

                if (result.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Gán department cho user thành công"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Lỗi server: {ex.Message}"
                });
            }
        }
    }
}
