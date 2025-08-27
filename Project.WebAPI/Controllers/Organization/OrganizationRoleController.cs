using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.OrganizationRole;
using Project.Service.Service.OrganizationRoles;
using Project.Shared.Common;
using System.Security.Claims; // Đảm bảo có using này
using System.Linq; // Đảm bảo có using này

namespace Project.WebAPI.Controllers.Organization
{
    /// <summary>
    /// API quản lý role và permission trong tổ chức - dành cho trưởng đơn vị
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrganizationRoleController : ControllerBase
    {
        private readonly IOrganizationRoleService _organizationRoleService;

        public OrganizationRoleController(IOrganizationRoleService organizationRoleService)
        {
            _organizationRoleService = organizationRoleService;
        }

        // Giữ lại phương thức GetCurrentUserId() này vì nó xử lý tốt hơn
        // bằng cách kiểm tra nhiều loại claim và sử dụng TryParse.
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                              User.FindFirst("UserId")?.Value ??
                              User.FindFirst("sub")?.Value;

            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        #region Role Management

        /// <summary>
        /// Tạo role tùy chỉnh mới cho tổ chức
        /// </summary>
        [HttpPost("create-role")]
        public async Task<IActionResult> CreateCustomRole([FromBody] CreateCustomRoleRequest request)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.CreateCustomRoleAsync(adminUserId, request);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Tạo role thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Cập nhật thông tin role tùy chỉnh
        /// </summary>
        [HttpPut("update-role/{roleId}")]
        public async Task<IActionResult> UpdateCustomRole(int roleId, [FromBody] UpdateCustomRoleRequest request)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.UpdateCustomRoleAsync(adminUserId, roleId, request);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Cập nhật role thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Xóa role tùy chỉnh (chỉ khi không còn user nào sử dụng)
        /// </summary>
        [HttpDelete("delete-role/{roleId}")]
        public async Task<IActionResult> DeleteCustomRole(int roleId)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.DeleteCustomRoleAsync(adminUserId, roleId);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Xóa role thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy chi tiết role theo ID
        /// </summary>
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetRoleById(int roleId)
        {
            var result = await _organizationRoleService.GetCustomRoleByIdAsync(roleId);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy chỉ các role tùy chỉnh của tổ chức
        /// </summary>
        [HttpGet("organization/{organizationId}/custom-roles")]
        public async Task<IActionResult> GetCustomRolesByOrganization(int organizationId)
        {
            var result = await _organizationRoleService.GetCustomRolesByOrganizationAsync(organizationId);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        #endregion

        #region Permission Management

        /// <summary>
        /// Thêm quyền vào role (không ghi đè quyền hiện có)
        /// </summary>
        [HttpPost("role/{roleId}/add-permissions")]
        public async Task<IActionResult> AddPermissionsToRole(int roleId, [FromBody] List<int> permissionIds)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.AddPermissionsToRoleAsync(adminUserId, roleId, permissionIds);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Thêm quyền thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Xóa quyền khỏi role
        /// </summary>
        [HttpPost("role/{roleId}/remove-permissions")]
        public async Task<IActionResult> RemovePermissionsFromRole(int roleId, [FromBody] List<int> permissionIds)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.RemovePermissionsFromRoleAsync(adminUserId, roleId, permissionIds);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Xóa quyền thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Cập nhật toàn bộ quyền của role (ghi đè tất cả quyền hiện có)
        /// </summary>
        [HttpPut("role/{roleId}/permissions")]
        public async Task<IActionResult> UpdateRolePermissions(int roleId, [FromBody] List<int> permissionIds)
        {



            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.UpdateRolePermissionsAsync(adminUserId, roleId, permissionIds);






            if (result.IsSuccess)
                return Ok(new { success = true, message = "Cập nhật quyền thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy danh sách quyền hiện tại của role
        /// </summary>
        [HttpGet("role/{roleId}/permissions")]
        public async Task<IActionResult> GetRolePermissions(int roleId)
        {
            var result = await _organizationRoleService.GetRolePermissionsAsync(roleId);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy danh sách quyền có thể thêm vào role (chưa có)
        /// </summary>
        [HttpGet("role/{roleId}/available-permissions")]
        public async Task<IActionResult> GetAvailablePermissionsForRole(int roleId)
        {
            var result = await _organizationRoleService.GetAvailablePermissionsForRoleAsync(roleId);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy tất cả quyền trong hệ thống
        /// </summary>
        [HttpGet("permissions")]
        public async Task<IActionResult> GetAllPermissions()
        {
            var result = await _organizationRoleService.GetAllPermissionsAsync();

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        #endregion

        #region User Role Management

        /// <summary>
        /// Gán role cho user (chỉ trong cùng tổ chức)
        /// </summary>
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleRequest request)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.AssignRoleToUserAsync(adminUserId, request.UserId, request.RoleId);

            if (result.IsSuccess)
                return Ok(new { success = true, message = "Gán role thành công" });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy danh sách user theo role và tổ chức
        /// </summary>
        [HttpGet("role/{Name}/organization/{organizationId}/users")]
        public async Task<IActionResult> GetUsersByRoleAndOrganization(String Name, int organizationId)
        {
            var result = await _organizationRoleService.GetUsersByRoleAndOrganizationAsync(Name, organizationId);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy danh sách user trong một tổ chức, có thể lọc và loại trừ user hiện tại.
        /// </summary>
        [HttpGet("organization/{organizationId}/users")]
        public async Task<IActionResult> GetUsersByOrganization(
            int organizationId,
            [FromQuery] bool includeCurrentUser = true,
            [FromQuery] string searchTerm = null)
        {
            int currentUserId = GetCurrentUserId();
            var result = await _organizationRoleService.GetUsersByOrganizationAsync(organizationId, includeCurrentUser, currentUserId, searchTerm);

            if (result.IsSuccess)
                return Ok(new { success = true, data = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        #endregion

        #region Authorization Check

        /// <summary>
        /// Kiểm tra user có quyền quản lý role trong tổ chức không
        /// </summary>
        [HttpGet("can-manage/{organizationId}")]
        public async Task<IActionResult> CanManageRole(int organizationId)
        {
            var adminUserId = GetCurrentUserId();
            var result = await _organizationRoleService.CanManageRoleAsync(adminUserId, organizationId);

            if (result.IsSuccess)
                return Ok(new { success = true, canManage = result.Data });

            return BadRequest(new { success = false, message = result.Error });
        }

        #endregion
    }

    /// <summary>
    /// Request model để gán role cho user
    /// </summary>
    public class AssignRoleRequest
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
