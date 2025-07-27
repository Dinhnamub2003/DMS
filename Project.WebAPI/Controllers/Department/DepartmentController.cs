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
    }
}
