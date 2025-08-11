
using Microsoft.AspNetCore.Mvc;
using Project.Data.Entity;
using Project.Service.Service.DepartmentManager;
using Project.Service.Service.OrganizationManager.Organizations;
using System.Security.Claims;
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
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin đơn vị thành công thành công" })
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
                ? Ok(new { success = true, data = result.Data, message = "Lấy thông tin đơn vị thành công thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
