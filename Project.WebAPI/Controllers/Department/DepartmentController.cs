using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DepartmentManager;

namespace Project.WebAPI.Controllers.Department
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController(IDepartmentService departmentService) : ControllerBase
    {
        [HttpGet("get-departments/{userId}")]
        public async Task<IActionResult> GetDepartmentsByUserId(int userId)
        {
            var result = await departmentService.GetDepartmentsByUserId(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách phòng ban thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
