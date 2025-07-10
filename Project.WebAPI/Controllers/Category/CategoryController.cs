using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.CategoryManager;

namespace Project.WebAPI.Controllers.Category
{

    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet("get-categories/{userId}")]
        public async Task<IActionResult> GetCategoriesByUserId(int userId)
        {
            var result = await categoryService.GetCategoriesByUserId(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách danh mục thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
