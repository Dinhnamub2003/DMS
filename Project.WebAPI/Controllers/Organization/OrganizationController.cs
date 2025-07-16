
using Microsoft.AspNetCore.Mvc;
using Project.Data.Entity;
using Project.Service.Service.DepartmentManager;
using Project.Service.Service.OrganizationManager;
namespace Project.WebAPI.Controllers.Organization
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationController(IOrganizationService organizationService) : ControllerBase
    {
        [HttpGet("get-organization/{userId}")]
        public async Task<IActionResult> GetOrganizationByUser(int userId)
        {
            var result = await organizationService.GetOrganizationByUser(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin đơn vị thành công thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
