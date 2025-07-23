using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentGoController(IDocumentGoService documentService) : ControllerBase
    {
        [HttpGet("list-document-go/{userId}")]
        public async Task<IActionResult> GetAllDocument(int userId, int pageIndex = 1, int pageSize = 10)
        {
            var result = await documentService.GetAllDocumentByUser(userId, pageIndex, pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("add-document-go")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentGoAddModel model)
        {
            //userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            //if (userId <= 0)
            //{
            //    return Unauthorized(new { success = false, message = "Unauthorized access" });
            //}
            //if (model == null)
            //{
            //    return BadRequest(new { success = false, message = "Invalid document data" });
            //}
            var result = await documentService.AddDocument(model,userId);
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
        public async Task<IActionResult> GetDocumentCreated(int created, int pageIndex = 1, int pageSize = 10)
        {
            var result = await documentService.GetAllDocumentCreated(created,pageIndex,pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }


    }
}
