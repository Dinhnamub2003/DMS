using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.ComponentReferenceTemplate;
using System.Runtime.CompilerServices;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComponentReferenceTemplateController(IComponentReferenceTemplateService componentReferenceTemplateService) : ControllerBase
    {
        [HttpGet("get-list-coponent-reference")]
        public async Task<IActionResult> GetListCoponentReference()
        {
            var result = await componentReferenceTemplateService.GetAllComponentReferenceTemplatesAsync();
            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    data = result.Data,
                    message = "Lấy danh sách thành công"
                });
            }
            return BadRequest(new
            {
                success = false,
                message = result.Error
            });

        }
    }
}
