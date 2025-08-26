using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.UserModel;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Service.Service.UserManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.User
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController(IUserService userService, IPermissionService permissionService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpGet("get-users-management")]
        public async Task<IActionResult> GetUsersManagement(int pageIndex = 1, int pageSize = 10, string? keyword = null, int? organizationId = null, int? departmentId = null, int? roleId = null)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }

            var result = await userService.GetUsersManagementAsync(pageIndex, pageSize, keyword, organizationId, departmentId, roleId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-user-management-by-id/{id}")]
        public async Task<IActionResult> GetUserManagementById(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }

            var result = await userService.GetUserManagementByIdAsync(id);
            if (result.Data == null)
            {
                return NotFound(new { success = false, message = "User not found" });
            }
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] UserAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model data", errors = ModelState });
            }
            var result = await userService.CreateUserAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Tạo người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] AdminCreateModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }


            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "CREATE_USER");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to create new user for this organization"
                });
            }


            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model data", errors = ModelState });
            }
            var result = await userService.CreateAdminAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Tạo tài khoản admin thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPut("update-user/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (id != model.Id)
            {
                return BadRequest(new { success = false, message = "ID in URL does not match ID in body" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model data", errors = ModelState });
            }
            var result = await userService.UpdateUserAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Cập nhật người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("can-delete-user/{id}")]
        public async Task<IActionResult> CanDeleteUser(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await userService.CanDeleteUserAsync(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Có quyền xóa người dùng này" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-user/{id}")]
        public async Task<IActionResult> SoftDeleteUser(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await userService.SoftDeleteUserAsync(id, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xóa người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("restore-user/{id}")]
        public async Task<IActionResult> RestoreUser(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await userService.RestoreUserManagementAsync(id, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Khôi phục người dùng thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy danh sách quyền của user theo userId có phân trang
        /// </summary>
        [HttpPost("get-user-permissions-paged")]
        public async Task<IActionResult> GetUserPermissionsPaged([FromBody] UserPermissionPagingRequest request)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model data", errors = ModelState });
            }

            var result = await permissionService.GetUserPermissionsByUserIdPagedAsync(request);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách quyền của user thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
