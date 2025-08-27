using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentArriveController(IDocumentArriveService documentArriveService, IPermissionService permissionService, ILogger<DocumentArriveController> logger) : ControllerBase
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
            logger.LogInformation("Storing document arrive for user {UserId}", UserId);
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
            var result = await documentArriveService.StoreDocumentArrive(model, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully stored document {DocumentId} for user {UserId}", result.Data.Id, UserId);
                return Ok(new { success = true, message = "Thêm công văn đến thành công", data = result.Data.Id });
            }
            else
            {
                logger.LogWarning("Failed to store document arrive for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("list-document-arrive")]
        public async Task<IActionResult> GetAllDocumentArrive([FromQuery] DocumentFilterModel filterModel)
        {
            logger.LogInformation("Getting all document arrives for user {UserId}, page {PageIndex}, size {PageSize}", UserId, filterModel.PageIndex, filterModel.PageSize);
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
            var result = await documentArriveService.GetAllDocumentArriveByCreated(filterModel,UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved {Count} document arrives for user {UserId}", result.Data?.Count ?? 0, UserId);
                return Ok(new { success = true, data = result.Data });
            }
            else
            {
                logger.LogWarning("Failed to get document arrives for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("get-document-arrive/{id}")]
        public async Task<IActionResult> GetDocumentArriveById(int id)
        {
            logger.LogInformation("Getting document arrive {DocumentId} for user {UserId}", id, UserId);
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_INCOMING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentArriveService.GetDocumentById(id,UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully retrieved document arrive {DocumentId} for user {UserId}", id, UserId);
                return Ok(new { success = true, data = result.Data });
            }
            else
            {
                logger.LogWarning("Failed to get document arrive {DocumentId} for user {UserId}: {Error}", id, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
    }
}
