using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DepartmentModel;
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
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin phòng ban thành công" })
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
        [HttpPost("create-department")]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model data", errors = ModelState });
            }
            var result = await departmentService.CreateDepartmentAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Tạo phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPut("update-department/{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentUpdateModel model)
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
            var result = await departmentService.UpdateDepartmentAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Cập nhật phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("can-delete-department/{id}")]
        public async Task<IActionResult> CanDeleteDepartment(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.CanDeleteDepartmentAsync(id,UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Có quyền xóa phòng ban này" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-department/{id}")]
        public async Task<IActionResult> SoftDeleteDepartment(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.SoftDeleteDepartmentAsync(id, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xóa phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("restore-department/{id}")]
        public async Task<IActionResult> RestoreDepartment(int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.RestoreDepartmentAsync(id, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Khôi phục phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-department-management")]
        public async Task<IActionResult> GetListDepartmentManagement()
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await departmentService.GetListDepartmentManagement(UserId);
            if (result.Data == null || result.Data.Count == 0)
            {
                return NotFound(new { success = false, message = "Department not found in the organization" });
            }
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
