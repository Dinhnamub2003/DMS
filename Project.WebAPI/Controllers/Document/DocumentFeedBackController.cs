using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentFeedbackManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentFeedbackController(IDocumentFeedbackService documentFeedbackService, ILogger<DocumentFeedbackController> logger) : ControllerBase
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
            logger.LogInformation("Adding feedback for document {DocumentId} by user {UserId}", model.DocumentId, UserId);
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentFeedbackService.AddDocumentFeedback(model, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully added feedback for document {DocumentId} by user {UserId}", model.DocumentId, UserId);
                return Ok(new { success = true, message = "Thêm mới ý kiến thành công" });
            }
            else
            {
                logger.LogWarning("Failed to add feedback for document {DocumentId} by user {UserId}: {Error}", model.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpGet("get-feedback/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            logger.LogInformation("Getting feedback {FeedbackId} by user {UserId}", id, UserId);
            var result = await documentFeedbackService.GetFeedbackById(id);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved feedback {FeedbackId} by user {UserId}", id, UserId);
                return Ok(new { success = true, data = result.Data, message = "Lấy ý kiến thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get feedback {FeedbackId} by user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpPut("edit-feedback/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] DocumentFeedbackUpdateModel model)
        {
            logger.LogInformation("Updating feedback {FeedbackId} by user {UserId}", id, UserId);
            var result = await documentFeedbackService.UpdateDocumentFeedback(model, id);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully updated feedback {FeedbackId} by user {UserId}", id, UserId);
                return Ok(new { success = true, message = "Chỉnh sửa ý kiến thành công" });
            }
            else
            {
                logger.LogWarning("Failed to update feedback {FeedbackId} by user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpDelete("delete-feedback/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            logger.LogInformation("Deleting feedback {FeedbackId} by user {UserId}", id, UserId);
            var result = await documentFeedbackService.DeleteDocumentFeedback(id);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully deleted feedback {FeedbackId} by user {UserId}", id, UserId);
                return Ok(new { success = true, message = "Xóa ý kiến thành công" });
            }
            else
            {
                logger.LogWarning("Failed to delete feedback {FeedbackId} by user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpGet("get-list-feedback/{documentId}")]
        public async Task<IActionResult> GetByDocument(int documentId)
        {
            logger.LogInformation("Getting feedbacks for document {DocumentId} by user {UserId}", documentId, UserId);
            var result = await documentFeedbackService.GetFeedbacksByDocumentId(documentId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved {Count} feedbacks for document {DocumentId} by user {UserId}", result.Data?.Count ?? 0, documentId, UserId);
                return Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách ý kiến thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get feedbacks for document {DocumentId} by user {UserId}: {Error}", documentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
    }
}
