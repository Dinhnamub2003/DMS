using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentArriveController(IDocumentArriveService documentArriveService) : ControllerBase
    {
        [HttpPost("store-document")]
        public async Task<IActionResult> StoreDocumentArrive([FromForm] DocumentArriveAddModel model)
        {
            var result = await documentArriveService.StoreDocumentArrive(model);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thêm công văn đến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
