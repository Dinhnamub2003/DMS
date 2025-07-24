using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentShare
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentShareController(IDocumentShareService documentShareService, IPermissionService permissionService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpPost("share-document")]
        public async Task<IActionResult> ShareDocument([FromForm] DocumentShareAddModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SUBMIT_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentShareService.ShareDocumentWithPurpose(model, UserId);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-shared-with-me")]
        public async Task<IActionResult> GetSharedWithUser( int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetSharedDocumentsForUserAsync(UserId, pageSize,pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("detail-shared-document/{documentId}")]
        public async Task<IActionResult> GetSharedDocument(int documentId)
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
            var result = await documentShareService.GetSharedDocumentById(documentId, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPut("handle-document/{documentId}")]
        public async Task<IActionResult> HandleDocument(int documentId, [FromQuery] string status)
        {
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PROCESS_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentShareService.HandleDocument(documentId, status);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Cập nhật trạng thái thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpDelete("recall-document/{documentId}")]
        public async Task<IActionResult> RecallDocument(int documentId)
        {
            var result = await documentShareService.RecallDocumentShared(documentId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thu hồi công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-shared-document-by-me")]
        public async Task<IActionResult> GetSharedDocumentByUser(int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetSharedDocumentsByMe(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-shared-document-by-me/detail/{documentId}")]
        public async Task<IActionResult> GetSharedDocumentByMe( int documentId)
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
            var result = await documentShareService.GetDetailSharedDocumentByMe(UserId, documentId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết công văn đã chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        
    }
}
