using Microsoft.AspNetCore.Mvc;
using Project.Data.Enum;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentShareManager;

namespace Project.WebAPI.Controllers.DocumentShare
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentShareController(IDocumentShareService documentShareService) : ControllerBase
    {


        [HttpPost("share-document")]
        public async Task<IActionResult> ShareDocument(
        [FromForm] List<int> userIds,
        [FromForm] int documentId,
        [FromForm] int createdBy,
        [FromForm] SharePurpose purpose,
        [FromForm] string request)
        {
            var result = await documentShareService.ShareDocumentWithPurpose(userIds, documentId, createdBy, purpose, request);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-shared-with-me/{userId}")]
        public async Task<IActionResult> GetSharedWithUser(int userId)
        {
            var result = await documentShareService.GetSharedDocumentsForUserAsync(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("detail-shared-document/{documentId}")]
        public async Task<IActionResult> GetSharedDocument(int documentId)
        {
            var result = await documentShareService.GetSharedDocumentById(documentId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPut("handle-document/{documentId}")]
        public async Task<IActionResult> HandleDocument(int documentId, [FromQuery] string status)
        {
            var result = await documentShareService.HandleDocument(documentId, status);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Cập nhật trạng thái thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpDelete("recall-document/{documentId}")]
        public async Task<IActionResult> RecallDocument(int documentId)
        {
            var result = await documentShareService.RecallDocumentShared(documentId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thu hồi công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
