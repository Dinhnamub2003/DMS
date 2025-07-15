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
        [HttpGet("list-document/{userId}")]
        public async Task<IActionResult> GetAllDocument(int userId)
        {
            //userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            //if (userId <= 0)
            //{
            //    return Unauthorized(new { success = false, message = "Unauthorized access" });
            //}
            var result = await documentService.GetAllDocumentByUser(userId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("add-document")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentGoAddModel model, int userId)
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

        [HttpGet("get-document/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var result = await documentService.GetDocumentById(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy công văn thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-documents/{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var result = await documentService.DeleteDocument(id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa văn bản thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
