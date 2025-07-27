using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.CategoryManager;
using System.Security.Claims;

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
            if(UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await categoryService.GetCategoriesByUserId(UserId,keyword);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách danh mục thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
