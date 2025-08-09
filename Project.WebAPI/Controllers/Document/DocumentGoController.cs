using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Logging;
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
    public class DocumentGoController(IDocumentGoService documentService, IPermissionService permissionService, ILogger<DocumentGoController> logger) : ControllerBase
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
            logger.LogInformation("Getting all documents for user {UserId}, page {PageIndex}, size {PageSize}", UserId, pageIndex, pageSize);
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
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved {Count} documents for user {UserId}", result.Data?.Count ?? 0, UserId);
                return Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get documents for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }


        [HttpPost("add-document-go")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentGoAddModel model)
        {
            logger.LogInformation("Adding new document for user {UserId}", UserId);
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
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully added document {DocumentId} for user {UserId}", result.Data.Id, UserId);
                return Ok(new { success = true, message = "Thêm mới công văn thành công", data = result.Data.Id });
            }
            else
            {
                logger.LogWarning("Failed to add document for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpGet("get-document-go/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            logger.LogInformation("Getting document {DocumentId} for user {UserId}", id, UserId);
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
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved document {DocumentId} for user {UserId}", id, UserId);
                return Ok(new { success = true, data = result.Data, message = "Lấy công văn thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get document {DocumentId} for user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpDelete("delete-document-go/{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            logger.LogInformation("Deleting document {DocumentId} by user {UserId}", id, UserId);
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "DELETE_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentService.DeleteDocument(id,UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully deleted document {DocumentId} by user {UserId}", id, UserId);
                return Ok(new { success = true, message = "Xóa văn bản thành công" });
            }
            else
            {
                logger.LogWarning("Failed to delete document {DocumentId} by user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("get-document-created")]
        public async Task<IActionResult> GetDocumentCreated(int pageIndex = 1, int pageSize = 10)
        {
            logger.LogInformation("Getting documents created by user {UserId}, page {PageIndex}, size {PageSize}", UserId, pageIndex, pageSize);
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
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved {Count} created documents for user {UserId}", result.Data?.Count ?? 0, UserId);
                return Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get created documents for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpPut("update-document-go")]
        public async Task<IActionResult> UpdateDocumentGo(DocumentGoUpdateModel documentGoUpdateModel)
        {
            logger.LogInformation("Update documents {DocumentId} by user {UserId} ", documentGoUpdateModel.Id, UserId);
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "EDIT_DOCUMENT");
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
            var result = await documentService.UpdateDocumentAsync(documentGoUpdateModel, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully updated  documents {DocumentID} for user {UserId}", documentGoUpdateModel.Id, UserId);
                return Ok(new { success = true, data = result.Data, message = "Cập nhật công văn thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get updated documents {DocumentId} by user {UserId}: {Error}", documentGoUpdateModel.Id,UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }


    }
}

