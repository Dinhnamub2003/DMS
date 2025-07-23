using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentShareManager;

namespace Project.WebAPI.Controllers.DocumentShare
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentShareController(IDocumentShareService documentShareService) : ControllerBase
    {


        [HttpPost("share-document")]
        public async Task<IActionResult> ShareDocument([FromForm] DocumentShareAddModel model)
        {
            var result = await documentShareService.ShareDocumentWithPurpose(model);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-shared-with-me/{userId}")]
        public async Task<IActionResult> GetSharedWithUser(int userId, int pageSize = 10, int pageIndex = 1)
        {
            var result = await documentShareService.GetSharedDocumentsForUserAsync(userId,pageSize,pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("detail-shared-document/{documentId}/userId/{userId}")]
        public async Task<IActionResult> GetSharedDocument(int documentId, int userId)
        {
            var result = await documentShareService.GetSharedDocumentById(documentId, userId);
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
        [HttpGet("get-shared-document-by-me/{createdBy}")]
        public async Task<IActionResult> GetSharedDocumentByUser(int createdBy,int pageSize = 10, int pageIndex = 1)
        {
            var result = await documentShareService.GetSharedDocumentsByMe(createdBy, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-shared-document-by-me/{createdBy}/detail/{documentId}")]
        public async Task<IActionResult> GetSharedDocumentByMe(int createdBy, int documentId)
        {
            var result = await documentShareService.GetDetailSharedDocumentByMe(createdBy, documentId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết công văn đã chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        
    }
}
