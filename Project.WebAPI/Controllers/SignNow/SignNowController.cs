using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.SignDocumentModel;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Permissons;
using Project.Service.Service.SignNowManager;
using System.Security.Claims;
using System.Text.Json;

namespace Project.WebAPI.Controllers.SignNow
{
    [ApiController]
    [Route("/api/[controller]")]
    public class SignNowController(ISignNowService signNowService, IPermissionService permissionService, IDocumentShareService documentShareService, IDocumentProcessService documentProcessService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpPost("get-access-token")]
        [Authorize(Roles = "ORG_LEADER")]
        public async Task<IActionResult> GetAccessToken()
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SIGN_FINAL_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to do this"
                });
            }
            var token = await signNowService.GetAccessToken(UserId);
            return token.IsSuccess ? Ok(new { success = true, data = token.Data, message = "Get access token success" })
                  : BadRequest(new { success = false, message = token.Error });
        }
        [HttpPost("upload-document/file/{fileId}/document/{documentId}")]
        [Authorize(Roles = "ORG_LEADER")]
        public async Task<IActionResult> UploadDocumentForSign(int fileId, int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SIGN_FINAL_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to do this"
                });
            }
            var result = await signNowService.UploadFileToSignNowAsync(fileId, documentId, UserId);
            return result.IsSuccess ? Ok(new { success = true, data = result.Data, message = "Upload document file success" })
                  : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("create-sign-link/{documentId}/{documentSignNowId}")]
        [Authorize(Roles = "ORG_LEADER")]
        public async Task<IActionResult> CreateSignLink(int documentId, string documentSignNowId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SIGN_FINAL_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to do this"
                });
            }
            var result = await signNowService.GetEmbeddedLinkAsync(documentId, documentSignNowId, UserId);

            return result.IsSuccess ? Ok(new { success = true, data = result.Data, message = "Create sign link success" })
                  : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("check-signature-and-download/{documentSignNowId}")]
        [AllowAnonymous]
        [Authorize(Roles = "ORG_LEADER")]
        public async Task<IActionResult> CheckSignatureAndDownload(string documentSignNowId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SIGN_FINAL_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to do this"
                });
            }
            var result = await signNowService.CheckSignatureAndDownloadAsync(documentSignNowId, UserId);
            if (result.IsSuccess)
            {
                var document = await signNowService.GetSignDocumentInDatabase(documentSignNowId);
                if (!document.IsSuccess)
                    return BadRequest(new { success = false, message = document.Error });
                var documentShare = await documentShareService.GetSharedDocumentById(document.Data.DocumentId, UserId);
                if (!documentShare.IsSuccess)
                    return NotFound(new { success = false, message = documentShare.Error });
                var updateModel = new DocumentProcessUpdateModel
                {
                    DocumentShareId = documentShare.Data.Id,
                    Status = Data.Enum.ProcessStatus.Signed,
                    TargetNameId = document.Data.CreatedBy
                };
                var resultProcess = await documentProcessService.UpdateDocumentProcess(updateModel);
                if (resultProcess.IsSuccess)
                {
                    await documentShareService.FinishDocument(documentShare.Data.Id);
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
            return result.IsSuccess
                ? Ok(new { success = true, message = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("conenctive_signnow")]
        [Authorize(Roles = "ORG_LEADER")]
        public async Task<IActionResult> ConnectiveToSignNow([FromForm] SingNowConnectiveModel signNowAccount)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "SIGN_FINAL_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to do this"
                });
            }
            if (signNowAccount == null)
            {
                return BadRequest(new { success = false, message = "Invalid SignNow account data" });
            }
            var result = await signNowService.ConnectiveToSignNow(signNowAccount, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Connected to SignNow successfully" })
                : BadRequest(new { success = false, message = result.Error });

        }
        [HttpGet("get-signer-name-by-document-id/{documentId}")]

        public async Task<IActionResult> GetSignerNameByDocumentId(int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }  
            var result = await signNowService.GetSignerNameByDocumentIdAsync(documentId);
            return result.IsSuccess ? Ok(new { success = true, data = result.Data, message = "Get signer name by document id successfully" })
                  : BadRequest(new { success = false, message = result.Error });
        }

    
    }
}
