using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.DocumentTransferManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentTransfer
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTransferController(IDocumentTransferService documentTransferService, IPermissionService permissionService) : ControllerBase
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
            var result = await documentTransferService.GetDocumentTransfersByUserAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách công văn chuyển giao thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-list-document-transfer_created")]
        public async Task<IActionResult> GetDocumentTransferCreated(int pageIndex = 1, int pageSize = 10)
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
            var result = await documentTransferService.GetDocumentTransfersCreatedAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Lấy danh sách công văn chuyển giao đã tạo thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("accept-document-transfer")]
        public async Task<IActionResult> AcceptDocumentTransfer([FromQuery] int documentTransferId)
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
            var result = await documentTransferService.AcceptDocumentTransfer(documentTransferId, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Chấp nhận công văn chuyển giao thành công", data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("create-document-transfer")]
        public async Task<IActionResult> CreateDocumentTransfer([FromBody] DocumentTransferAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.CreateDocumentTransferAsync(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Tạo công văn chuyển giao thành công", data = result.Data.Id })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-document-by-transfer-id")]
        public async Task<IActionResult> GetDocumentByTransferId([FromQuery] int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentTransferService.GetDocumentByDocumentTransferId(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy công văn chuyển giao thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
