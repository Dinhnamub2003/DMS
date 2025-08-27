using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Service.Service.DocumentTransferManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentTransfer
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTransferController(IDocumentTransferService documentTransferService, IPermissionService permissionService, ILogger<DocumentTransferController> logger,
        IDocumentShareService documentShareService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpGet("get-list-document-transfer")]
        public async Task<IActionResult> GetDocumentTransferShared(int pageIndex = 1, int pageSize = 10)
        {
            logger.LogInformation("Getting document transfers for user {UserId}, page {PageIndex}, size {PageSize}", UserId, pageIndex, pageSize);
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_INCOMING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.GetDocumentTransfersByUserAsync(UserId, pageSize, pageIndex);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved {Count} document transfers for user {UserId}", result.Data?.Count ?? 0, UserId);
                return Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách công văn chuyển giao thành công" });
            }
            else
            {
                logger.LogWarning("Failed to get document transfers for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("get-list-document-transfer_created")]
        public async Task<IActionResult> GetDocumentTransferCreated(int pageIndex = 1, int pageSize = 10)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_INCOMING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.GetDocumentTransfersCreatedAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách công văn chuyển giao đã tạo thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("accept-document-transfer")]
        public async Task<IActionResult> AcceptDocumentTransfer([FromQuery] int documentTransferId, int workflowId)
        {
            logger.LogInformation("Accepting document transfer {TransferId} by user {UserId}", documentTransferId, UserId);
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.AcceptDocumentTransfer(documentTransferId, workflowId, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully accepted document transfer {TransferId} by user {UserId}", documentTransferId, UserId);
                return Ok(new { success = true, message = "Chấp nhận công văn chuyển giao thành công", data = result.Data });
            }
            else
            {
                logger.LogWarning("Failed to accept document transfer {TransferId} by user {UserId}: {Error}", documentTransferId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpPost("create-document-transfer")]
        public async Task<IActionResult> CreateDocumentTransfer([FromBody] DocumentTransferAddModel model)
        {
            logger.LogInformation("Creating document transfer for document {DocumentId} by user {UserId}", model.DocumentId, UserId);
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "CREATE_INCOMING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.CreateDocumentTransferAsync(model, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully created document transfer {TransferId} for document {DocumentId} by user {UserId}", result.Data, model.DocumentId, UserId);
            
                return Ok(new { success = true, message = "Tạo công văn chuyển giao thành công" });
            }
            else
            {
                logger.LogWarning("Failed to create document transfer for document {DocumentId} by user {UserId}: {Error}", model.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("get-infor-document-to-store-tracking-book")]
        public async Task<IActionResult> GetInforDocumentToStoreTrackingBook(int documentId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to write document tracking book"
                });
            }
            var result = await documentTransferService.GetInforDocumentToStoreTrackingBook(documentId, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Get information document to store tracking book successfully",
                    data = result.Data
                });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpGet("get-detail-document-transfer")]
        public async Task<IActionResult> GetDetailTransfer(int documentId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_INCOMING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to write document tracking book"
                });
            }
            var result = await documentTransferService.GetDetailDocumentTransfer(documentId, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Get information document to store tracking book successfully",
                    data = result.Data
                });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
    }
}
