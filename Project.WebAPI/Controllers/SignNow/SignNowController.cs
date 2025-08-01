using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.SignNowManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.SignNow
{
    [ApiController]
    [Route("/api[controller]")]
    public class SignNowController(ISignNowService signNowService) : ControllerBase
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
        [Authorize(Roles = "Org_leader")]
        public async Task<IActionResult> GetAccessToken()
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var token = await signNowService.GetAccessToken();
            return token.IsSuccess ? Ok(new { success = true, data = token.Data, message = "Get access token success" })
                  : BadRequest(new { success = false, message = token.Error });
        }
        [HttpPost("upload-document/file/{fileId}/document/{documentId}")]
        [Authorize(Roles = "Org_leader")]
        public async Task<IActionResult> UploadDocumentForSign(int fileId, int documentId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await signNowService.UploadFileToSignNowAsync(fileId, documentId, UserId);
            return result.IsSuccess ? Ok(new { success = true, data = result.Data, message = "Upload document file success" })
                  : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("create-sign-link/{documentSignNowId}")]
        [Authorize(Roles = "Org_leader")]
        public async Task<IActionResult> CreateSignLink(string documentSignNowId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await signNowService.GetEmbeddedLinkAsync(documentSignNowId, UserId);
            return result.IsSuccess ? Ok(new { success = true, data = result.Data, message = "Create sign link success" })
                  : BadRequest(new { success = false, message = result.Error });
        }
        [HttpPost("check-signature-and-download/{documentSignNowId}")]
        [AllowAnonymous] 
        public async Task<IActionResult> CheckSignatureAndDownload(string documentSignNowId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await signNowService.CheckSignatureAndDownloadAsync(documentSignNowId);
            return result.IsSuccess
                ? Ok(new { success = true, message = result.Data })
                : BadRequest(new { success = false, message = result.Error });
        }

    }
}
