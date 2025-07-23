using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.WebAPI.Middleware;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]

    public class DocumentGoController(IDocumentGoService documentService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }


        [HttpGet("list-document-go")]
        public async Task<IActionResult> GetAllDocument( int pageIndex = 1, int pageSize = 10)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentService.GetAllDocumentByUser(UserId, pageIndex, pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

    
        [HttpPost("add-document-go")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentGoAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentService.AddDocument(model, UserId);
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
        [HttpGet("get-document-created")]
        public async Task<IActionResult> GetDocumentCreated( int pageIndex = 1, int pageSize = 10)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentService.GetAllDocumentCreated(UserId, pageIndex,pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }


    }
}
