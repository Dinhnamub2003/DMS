using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.WorkflowModel;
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
        IWorkflowService workflowService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpPost("send-request-feedback")]
        public async Task<IActionResult> SendRequestFeedBack([FromBody] DocumentShareAddModel shareModel)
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
            var result = await documentShareService.SendRequestFeedBack(shareModel, UserId);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ công văn thành công."})
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-shared-with-me")]
        public async Task<IActionResult> GetSharedWithUser(int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetSharedDocumentsForUserAsync(UserId, pageSize, pageIndex);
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

            // Kiểm tra quyền hệ thống: VIEW_DOCUMENT
            var hasPermission = await permissionService.HasPermissionAsync(UserId, "VIEW_DOCUMENT");
            if (!hasPermission.IsSuccess || !hasPermission.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền xem công văn "
                });
            }

            var sharedAccessResult = await documentShareService.GetDocumentSharedAccessAsync(UserId, documentId);
            if (!sharedAccessResult.IsSuccess || sharedAccessResult.Data == null || !sharedAccessResult.Data.CanView)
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
        public async Task<IActionResult> GetSharedDocumentByMe(int documentId)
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
        [HttpPost("submit-document")]
        public async Task<IActionResult> SubmitDocument([FromBody] DocumentShareAddModel shareModel)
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
            // Find user with IsViewable and IsEditable permissions
            var processUser = shareModel.Model.FirstOrDefault(u => u.IsViewable && u.IsEditable)?.UserId ?? -1;

            var startWorkflowRequest = new StartWorkflowRequest
            {
                WorkflowId = (long) shareModel.WorkflowId,
                DocumentId = (long) shareModel.DocumentId,
                Condition = shareModel.Condition,
                StartUser = UserId,
                ProcessUser = processUser
            };

            var workflowResult = await workflowService.StartProcess(startWorkflowRequest);
            if (!workflowResult.IsSuccess)
            {
                return BadRequest(new { success = false, message = workflowResult.Error });
            }

            var result = await documentShareService.SubmitDocument(shareModel, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("submit-sign-document")]
        public async Task<IActionResult> SubmitForSignDocument([FromBody] DocumentShareAddModel shareModel)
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
            var result = await documentShareService.SubmitForSign(shareModel, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ thành công.",data = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("publish-document")]
        public async Task<IActionResult> PublishDocument([FromBody] DocumentShareAddModel shareModel)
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
            var result = await documentShareService.PublishDocument(shareModel, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Công văn đã được công bố." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("forward-document")]
        public async Task<IActionResult> ForwardDocument([FromBody] DocumentShareAddModel shareModel)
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
            var result = await documentShareService.ForwardDocument(shareModel, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Chia sẻ công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("send-back-document")]
        public async Task<IActionResult> SendBackDocument([FromBody] DocumentShareAddModel model)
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
            var result = await documentShareService.SendBackDocument(model, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Trả lại công văn thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-document-processing")]
        public async Task<IActionResult> GetListDocumentProcessing(int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetListDocumentProcessingAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đang xử lý thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-document-finished")]
        public async Task<IActionResult> GetListDocumentFinished(int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetListDocumentFinishedAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đã xử lý thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("list-document-pending")]
        public async Task<IActionResult> GetListDocumentPending(int pageSize = 10, int pageIndex = 1)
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
            var result = await documentShareService.GetListDocumentPendingAsync(UserId, pageSize, pageIndex);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, message = "Lấy danh sách công văn đang chờ xử lý thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
       

    }
}