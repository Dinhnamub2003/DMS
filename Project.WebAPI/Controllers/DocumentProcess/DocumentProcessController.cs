using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;

namespace Project.WebAPI.Controllers.DocumentProcess
{

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentProcessController(IDocumentProcessService documentProcessService) : ControllerBase
    {
        [HttpPost("process-document")]
        public async Task<IActionResult> ProcessDocument(
            [FromForm] int documentId,
            [FromForm] int userId,
            [FromForm] Project.Data.Enum.DocumentProcess status)
        {
            var result = await documentProcessService.ProcessDocumentAsync(documentId, userId, status);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xử lý công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-list-document-draft/{userId}")]
        public async Task<IActionResult> GetListDocumentDraftByUser(int userId)
        {
            var result = await documentProcessService.GetListDocumentDraftByUser(userId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Lấy danh sách công văn nháp thành công.", data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
