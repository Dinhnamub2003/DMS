using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.CategoryManager;
using System.Security.Claims;
using Project.Shared.Common;

namespace Project.WebAPI.Controllers.Category
{

    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController(ICategoryService categoryService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpGet("get-categories")]
        public async Task<IActionResult> GetCategoriesByUserId(string? keyword)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await categoryService.GetCategoriesByUserId(UserId, keyword);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách danh mục thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-category-by-id")]
        public async Task<IActionResult> GetCategoryById([FromQuery] List<int> id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await categoryService.GetCategoriesByListId(id, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh mục thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-list-category-by-organization")]
        public async Task<IActionResult> GetListCategoryByOrganization([FromQuery] int organizationId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await categoryService.GetAllCategoriesByOrganizationAsync(organizationId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách danh mục theo đơn vị thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-grouped-category-by-organization")]
        public async Task<IActionResult> GetGroupedCategoryByOrganization([FromQuery] int organizationId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await categoryService.GetGroupedCategoriesByOrganizationAsync(organizationId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy nhóm danh mục theo đơn vị thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
