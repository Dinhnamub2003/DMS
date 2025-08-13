using Microsoft.AspNetCore.Mvc;
using Project.Data.Entity;
using Project.Service.Service.DepartmentManager; // Giữ nguyên nếu cần
using Project.Service.Service.OrganizationManager.Organizations;
using System.Security.Claims;
using Project.Model.Model.OrganizationModel.OrganizationModel; // THÊM DÒNG NÀY ĐỂ SỬ DỤNG MODEL

namespace Project.WebAPI.Controllers.Organization
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationController(IOrganizationService organizationService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpGet("get-organization")]
        public async Task<IActionResult> GetOrganizationByUser(string? keyword)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await organizationService.GetOrganizationByUser(UserId, keyword);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin đơn vị thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-organization-by-current-user")]
        public async Task<IActionResult> GetCurrentOrganizationByUser()
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await organizationService.GetCurrentOrganizationIdByUser(UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin đơn vị thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        // NEW CRUD ENDPOINTS

        /// <summary>
        /// Tạo một tổ chức mới.
        /// </summary>
        /// <param name="model">Dữ liệu tạo tổ chức.</param>
        /// <returns>Thông tin tổ chức đã tạo.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrganization([FromBody] OrganizationCreateModel model)
        {
            // Có thể thêm kiểm tra quyền hoặc xác thực tại đây nếu cần
            if (model == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ." });
            }

            var result = await organizationService.CreateOrganizationAsync(model);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Tổ chức đã được tạo thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Lấy thông tin một tổ chức theo ID.
        /// </summary>
        /// <param name="id">ID của tổ chức.</param>
        /// <returns>Thông tin tổ chức.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrganizationById(int id)
        {
            var result = await organizationService.GetOrganizationByIdAsync(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin tổ chức thành công." })
                : NotFound(new { success = false, message = result.Error }); // Sử dụng NotFound nếu không tìm thấy
        }

        /// <summary>
        /// Lấy danh sách tất cả các tổ chức có phân trang và tìm kiếm.
        /// </summary>
        /// <param name="searchTerm">Từ khóa tìm kiếm (tên hoặc mô tả).</param>
        /// <param name="pageIndex">Chỉ số trang (mặc định là 1).</param>
        /// <param name="pageSize">Kích thước trang (mặc định là 10).</param>
        /// <returns>Danh sách tổ chức đã phân trang.</returns>
        [HttpGet] // Route mặc định là api/Organization, có thể thêm "all" nếu muốn rõ ràng hơn: [HttpGet("all")]
        public async Task<IActionResult> GetOrganizations(
            [FromQuery] string? searchTerm,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await organizationService.GetOrganizationsAsync(searchTerm, pageIndex, pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách tổ chức thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Cập nhật thông tin một tổ chức.
        /// </summary>
        /// <param name="id">ID của tổ chức cần cập nhật.</param>
        /// <param name="model">Dữ liệu cập nhật tổ chức.</param>
        /// <returns>Thông tin tổ chức đã cập nhật.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, [FromBody] OrganizationUpdateModel model)
        {
            if (model == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ." });
            }

            var result = await organizationService.UpdateOrganizationAsync(id, model);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Tổ chức đã được cập nhật thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        /// <summary>
        /// Xóa một tổ chức (soft delete).
        /// </summary>
        /// <param name="id">ID của tổ chức cần xóa.</param>
        /// <returns>Kết quả xóa.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganization(int id)
        {
            var result = await organizationService.DeleteOrganizationAsync(id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Tổ chức đã được xóa thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
