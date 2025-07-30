using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Permissons;
using Project.WebAPI.Middleware;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentGoController(IDocumentGoService documentService, IPermissionService permissionService) : ControllerBase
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
        public async Task<IActionResult> GetAllDocument(int pageIndex = 1, int pageSize = 10)
        {
            if (UserId <= 0)
            {

                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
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
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "CREATE_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentService.AddDocumentAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thêm mới công văn thành công", data = result.Data.Id })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-document-go/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentService.GetDocumentById(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy công văn thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpDelete("delete-document-go/{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "DELETE_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentService.DeleteDocument(id);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa văn bản thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-document-created")]
        public async Task<IActionResult> GetDocumentCreated(int pageIndex = 1, int pageSize = 10)
        {
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentService.GetAllDocumentCreated(UserId, pageIndex, pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }


    }
}

