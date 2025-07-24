using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentProcess
{

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentProcessController(IDocumentProcessService documentProcessService, IPermissionService permissionService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpPost("process-document")]
        public async Task<IActionResult> ProcessDocument(
            [FromForm] int documentId,
            [FromForm] Project.Data.Enum.DocumentProcess status)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await documentProcessService.ProcessDocumentAsync(documentId, UserId, status);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xử lý công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-list-document-draft")]
        public async Task<IActionResult> GetListDocumentDraftByUser(int pageIndex = 1, int pageSize = 10)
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
            var result = await documentProcessService.GetListDocumentDraftByUser(UserId, pageIndex, pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Lấy danh sách công văn nháp thành công.", data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
