using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DepartmentManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Department
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController(IDepartmentService departmentService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpGet("get-departments")]
        public async Task<IActionResult> GetDepartmentsByUserId(string? keyword)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.GetDepartmentsByUserId(UserId,keyword);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-department-in-organization")]
        public async Task<IActionResult> GetDepartmentInOrganization()
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.GetDepartmentInOrganizationAsync(UserId);
            if(result.Data == null || result.Data.Count == 0)
            {
                return NotFound(new { success = false, message = "Department not found in the organization" });
            }
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Get department sucess" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-department-by-organizationId/{organizationId}")]
        public async Task<IActionResult> GetDepartmentsByOrganizationId(int organizationId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.GetDepartmentsByOrganizationIdAsync(organizationId);
            if (result.Data == null)
            {
                return NotFound(new { success = false, message = "Department not found for the given organization ID" });
            }
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Get department by organization ID sucess" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
