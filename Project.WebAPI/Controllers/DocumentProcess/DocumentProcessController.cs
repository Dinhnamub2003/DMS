using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentProcess
{

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentProcessController(IDocumentProcessService documentProcessService, IPermissionService permissionService, IDocumentShareService documentShareService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpPost("accept-document")]
        public async Task<IActionResult> AcceptDocument(
            [FromForm] int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PROCESS_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentProcessService.AcceptDocument(documentId, UserId);
            if (result.IsSuccess)
            {
                await documentShareService.FinishDocument(documentId);
            }
            return result.IsSuccess
                ? Ok(new { success = true, message = "Duyệt công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPost("reject-document")]
        public async Task<IActionResult> RejectDocument(
          [FromForm] int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PROCESS_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentProcessService.RejectDocument(documentId, UserId);
            if(result.IsSuccess)
            {
                await documentShareService.FinishDocument(documentId);
            }
            return result.IsSuccess
                ? Ok(new { success = true, message = "Từ chối công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
