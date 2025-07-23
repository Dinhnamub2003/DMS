using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentFeedbackManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentFeedbackController(IDocumentFeedbackService documentFeedbackService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpPost("add-feedback")]
        public async Task<IActionResult> AddFeedback([FromForm] DocumentFeedbackAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentFeedbackService.AddDocumentFeedback(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thêm mới ý kiến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-feedback/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await documentFeedbackService.GetFeedbackById(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy ý kiến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPut("edit-feedback/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] DocumentFeedbackUpdateModel model)
        {
            var result = await documentFeedbackService.UpdateDocumentFeedback(model, id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Chỉnh sửa ý kiến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-feedback/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await documentFeedbackService.DeleteDocumentFeedback(id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa ý kiến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-list-feedback/{documentId}")]
        public async Task<IActionResult> GetByDocument(int documentId)
        {
            var result = await documentFeedbackService.GetFeedbacksByDocumentId(documentId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách ý kiến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
