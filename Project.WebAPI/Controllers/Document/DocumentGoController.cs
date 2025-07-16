using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentGoController(IDocumentGoService documentService) : ControllerBase
    {
        [HttpGet("list-document-go/{userId}")]
        public async Task<IActionResult> GetAllDocument(int userId)
        {
            var result = await documentService.GetAllDocumentByUser(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("add-document-go")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentGoAddModel model)
        {
            var result = await documentService.AddDocument(model);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thêm mới công văn thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-document-go/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var result = await documentService.GetDocumentById(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy công văn thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-document-go/{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var result = await documentService.DeleteDocument(id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa văn bản thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-document-created/{created}")]
        public async Task<IActionResult> GetDocumentCreated(int created)
        {
            var result = await documentService.GetAllDocumentCreated(created);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }


    }
}
