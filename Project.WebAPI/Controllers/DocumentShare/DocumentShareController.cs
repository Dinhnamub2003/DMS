using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Model.Model.WorkflowModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using Project.Service.Service.WorkflowManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.DocumentShare
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentShareController(IDocumentShareService documentShareService,
        IPermissionService permissionService,
        IWorkflowService workflowService, ILogger<DocumentShareController> logger, IDocumentArriveService documentArriveService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

      

        [HttpGet("list-shared-with-me")]
        public async Task<IActionResult> GetSharedWithUser([FromQuery] DocumentShareFilterModel filterModel)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentShareService.GetSharedDocumentsForUserAsync(filterModel, UserId);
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


           var hasPermission = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
            if (!hasPermission.IsSuccess || !hasPermission.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền xem công văn "
                });
            }

                var sharedAccessResult = await documentShareService.GetDocumentSharedAccessAsync(UserId, documentId);
                if (!sharedAccessResult.IsSuccess)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = sharedAccessResult.Error
                    });
                }

                if (sharedAccessResult.Data == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy thông tin chia sẻ cho người dùng."
                    });
                }

                if (!sharedAccessResult.Data.CanView)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = "Bạn không có quyền xem công văn này"
                    });
                }

                // Lấy chi tiết
                var result = await documentShareService.GetSharedDocumentById(documentId, UserId);
                return result.IsSuccess
                    ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết thành công." })
                    : BadRequest(new { success = false, message = result.Error });
            }

        [HttpGet("detail-shared-document-arrive/{documentId}")]
        public async Task<IActionResult> GetSharedDocumentArrive(int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }


            // Cho phép nếu user có quyền xem văn bản đến hoặc đi
            var hasViewOutgoing = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
            var hasViewIncoming = await permissionService.HasPermissionAsync(UserId, "VIEW_INCOMING_DOCUMENT");
            if ((!hasViewOutgoing.IsSuccess || !hasViewOutgoing.Data) && (!hasViewIncoming.IsSuccess || !hasViewIncoming.Data))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền xem công văn"
                });
            }

           
            // Lấy chi tiết
            var result = await documentArriveService.GetDocumentById(documentId, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Xem chi tiết thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpGet("get-shared-document-by-me")]
        public async Task<IActionResult> GetSharedDocumentByUser([FromQuery] DocumentShareFilterModel model)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentShareService.GetSharedDocumentsByMe(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("get-shared-document-by-me/detail/{documentId}")]
        public async Task<IActionResult> GetSharedDocumentByMe(int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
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



        [HttpPost("submit-document-go")]
        public async Task<IActionResult> SubmitDocumentGo([FromBody] DocumentShareAddModel shareModel)
        {
            logger.LogInformation("Submitting document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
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
            // Find user with IsViewable and IsEditable permissions
            var processUser = shareModel.Model.FirstOrDefault(u => u.IsViewable && u.IsEditable)?.UserId ?? -1;

            var startWorkflowRequest = new StartWorkflowRequest
            {
                WorkflowId = (long)shareModel.WorkflowId,
                DocumentId = (long)shareModel.DocumentId,
                Condition = shareModel.Condition,
                StartUser = UserId,
                ProcessUser = processUser
            };

            var workflowResult = await workflowService.StartProcess(startWorkflowRequest);
            if (!workflowResult.IsSuccess)
            {
                return BadRequest(new { success = false, message = workflowResult.Error });
            }

            var result = await documentShareService.SubmitDocumentGo(shareModel, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully submitted document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
                return Ok(new { success = true, message = "Chia sẻ thành công." });
            }
            else
            {
                logger.LogWarning("Failed to submit document {DocumentId} by user {UserId}: {Error}", shareModel.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }

        [HttpPost("submit-document-arrive")]
        public async Task<IActionResult> SubmitDocumentArrive([FromBody] DocumentShareAddModel shareModel)
        {
            logger.LogInformation("Submitting document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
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
            // Find user with IsViewable and IsEditable permissions
            var processUser = shareModel.Model.FirstOrDefault(u => u.IsViewable && u.IsEditable)?.UserId ?? -1;

            var startWorkflowRequest = new StartWorkflowRequest
            {
                WorkflowId = (long)shareModel.WorkflowId,
                DocumentId = (long)shareModel.DocumentId,
                Condition = shareModel.Condition,
                StartUser = UserId,
                ProcessUser = processUser
            };

            var workflowResult = await workflowService.StartProcess(startWorkflowRequest);
            if (!workflowResult.IsSuccess)
            {
                return BadRequest(new { success = false, message = workflowResult.Error });
            }

            var result = await documentShareService.SubmitDocumentArrive(shareModel, UserId);
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully submitted document {DocumentId} by user {UserId}", shareModel.DocumentId, UserId);
                return Ok(new { success = true, message = "Chia sẻ thành công." });
            }
            else
            {
                logger.LogWarning("Failed to submit document {DocumentId} by user {UserId}: {Error}", shareModel.DocumentId, UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
        }
        [HttpGet("list-document-by-status")]
        public async Task<IActionResult> GetListDocumentPending([FromQuery] DocumentShareFilterModel filter)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_OUTGOING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            var result = await documentShareService.GetListDocumentByStatusAsync(filter);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đang chờ xử lý thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }

        [HttpPut("update-status-to-processing/{sharedId}")]
        public async Task<IActionResult> UpdateStatusToProcessing(int sharedId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }

            // Kiểm tra quyền VIEW_DOCUMENT
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "EDIT_OUTGOING_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }

            logger.LogInformation("User {UserId} is updating document share status to Processing", UserId);

            var result = await documentShareService.UpdateStatusToProcessing(UserId, sharedId);
            
            if (result.IsSuccess)
            {
                logger.LogInformation("Successfully updated document share status to Processing for user {UserId}", UserId);
                return Ok(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            else
            {
                logger.LogWarning("Failed to update document share status to Processing for user {UserId}: {Error}", UserId, result.Error);
                return BadRequest(new { success = false, message = result.Error });
            }
           
        }

    }
}