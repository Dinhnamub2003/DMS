using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using Project.Shared.Common;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentProcess
{

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentProcessController(IDocumentProcessService documentProcessService, IPermissionService permissionService, IDocumentShareService documentShareService, ILogger<DocumentProcessController> logger) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        //[HttpPost("accept-document")]
        //public async Task<IActionResult> AcceptDocument(
        //    [FromForm] int documentId)
        //{
        //    if (UserId <= 0)
        //    {
        //        return Unauthorized(new { success = false, message = "Unauthorized access" });
        //    }
        //    var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PROCESS_DOCUMENT");
        //    if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
        //    {
        //        return StatusCode(StatusCodes.Status403Forbidden, new
        //        {
        //            success = false,
        //            message = "Bạn không có quyền thực hiện chức năng này"
        //        });
        //    }
        //    var result = await documentProcessService.AcceptDocument(documentId, UserId);
        //    if (result.IsSuccess)
        //    {
        //        await documentShareService.FinishDocument(documentId);
        //    }
        //    return result.IsSuccess
        //        ? Ok(new { success = true, message = "Duyệt công văn thành công." })
        //        : BadRequest(new { success = false, message = result.Error });
        //}
        [HttpPost("accept-document")]
        public async Task<IActionResult> AcceptDocument([FromBody] DocumentShareAddModel shareModel)
        {
            logger.LogInformation("Accepting document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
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
                    message = "You don't have this permisison to do this action"
                });
            }
            var result = await documentShareService.SubmitDocument(shareModel, UserId);
            if(result.IsSuccess)
            {
                var resultProcess = await documentProcessService.AcceptDocument((int)shareModel.DocumentId, UserId);
                if (resultProcess.IsSuccess)
                {
                    await documentShareService.FinishDocument((int)shareModel.DocumentId);
                }
                else
                {
                    return BadRequest(new { success = false, message = resultProcess.Error });
                }
            }
            else
            {
                return BadRequest(new { success = false, message = result.Error });
            }
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully accepted document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
                return Ok(new { success = true, message = "Accpet document successful!" });
            }
            else
            {
                logger.LogWarning("Failed to accept document {DocumentId} by user {UserId}: {Error}", shareModel.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        //[HttpPost("reject-document")]
        //public async Task<IActionResult> RejectDocument(
        //  [FromForm] int documentId)
        //{
        //    if (UserId <= 0)
        //    {
        //        return Unauthorized(new { success = false, message = "Unauthorized access" });
        //    }
        //    var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PROCESS_DOCUMENT");
        //    if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
        //    {
        //        return StatusCode(StatusCodes.Status403Forbidden, new
        //        {
        //            success = false,
        //            message = "Bạn không có quyền thực hiện chức năng này"
        //        });
        //    }
        //    var result = await documentProcessService.RejectDocument(documentId, UserId);
        //    if(result.IsSuccess)
        //    {
        //        await documentShareService.FinishDocument(documentId);
        //    }
        //    return result.IsSuccess
        //        ? Ok(new { success = true, message = "Từ chối công văn thành công." })
        //        : BadRequest(new { success = false, message = result.Error });
        //}
        [HttpPost("reject-document")]
        public async Task<IActionResult> RejectDocument([FromBody] DocumentShareAddModel shareModel)
        {
            logger.LogInformation("Rejecting document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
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
                    message = "You don't have this permisison to do this action"
                });
            }
            var result = await documentShareService.SendBackDocument(shareModel, UserId);
            if (result.IsSuccess)
            {
                var resultProcess = await documentProcessService.RejectDocument((int)shareModel.DocumentId, UserId);
                if (resultProcess.IsSuccess)
                {
                    await documentShareService.FinishDocument((int)shareModel.DocumentId);
                }
                else
                {
                    return BadRequest(new { success = false, message = resultProcess.Error });
                }
            }
            else
            {
                return BadRequest(new { success = false, message = result.Error });
            }
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully rejected document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
                return Ok(new { success = true, message = "Reject document successful!" });
            }
            else
            {
                logger.LogWarning("Failed to reject document {DocumentId} by user {UserId}: {Error}", shareModel.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
    }
}
