using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentArriveController(IDocumentArriveService documentArriveService, IPermissionService permissionService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpPost("store-document")]
        public async Task<IActionResult> StoreDocumentArrive([FromForm] DocumentArriveAddModel model)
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
            var result = await documentArriveService.StoreDocumentArrive(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Thêm công văn đến thành công" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-document-arrive")]
        public async Task<IActionResult> GetAllDocumentArrive( int pageIndex = 1, int pageSize = 10)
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
            var result = await documentArriveService.GetAllDocumentByUser(UserId, pageIndex,pageSize);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-document-arrive/{id}")]
        public async Task<IActionResult> GetDocumentArriveById(int id)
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
            var result = await documentArriveService.GetDocumentById(id);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
