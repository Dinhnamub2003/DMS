using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.StamModel;
using Project.Service.Service.FileUploadManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.File
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController(IFileService fileService, IStampFileService stampFileService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpPost("files/{fileId}/upload-version")]
        public async Task<IActionResult> UploadFileVersion(int fileId, IFormFile file , bool isEncrypt)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "File không hợp lệ." });

            var result = await fileService.AddNewFileVersionAsync(fileId, file,UserId, isEncrypt);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Tạo phiên bản mới thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }


        [HttpGet("documents/{documentId}/latest-files")]
        public async Task<IActionResult> GetLatestFiles(int documentId, [FromQuery] bool isRelated)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            try
            {
                var result = await fileService.GetLatestFilesByDocumentAsync(documentId, isRelated,UserId);

                return result.IsSuccess
                         ? Ok(new { success = true, data = result.Data })
                         : BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Lỗi server: {ex.Message}" });
            }

        }

        [HttpGet("documents/{documentId}/files/versions")]
        public async Task<IActionResult> GetFileVersions([FromRoute] int documentId, [FromQuery] bool isRelated)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            try
            {
                var result = await fileService.GetFileVersionsByDocumentAndType(documentId, isRelated, UserId);
                return result.IsSuccess
                    ? Ok(new { success = true, data = result.Data })
                    : BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Lỗi server: {ex.Message}" });
            }
        }

        [HttpDelete("delete-blob")]
        public async Task<IActionResult> DeleteFileFromBlob([FromQuery] string blobName)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var result = await fileService.DeleteFileFromBlobAsync(blobName, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa file khỏi blob thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }


        [HttpGet("files/{fileId}/preview")]
        public async Task<IActionResult> GetFilePreviewUrl(int fileId)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            try
            {
                var result = await fileService.GenerateFilePreviewUrlAsync(fileId);
                
                return result.IsSuccess
                    ? Ok(new { 
                        success = true, 
                        data = new { 
                            previewUrl = result.Data,
                            message = "Preview URL generated successfully"
                        }
                    })
                    : BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        [HttpPost("upload-preview")]
        public async Task<IActionResult> UploadAndPreview(IFormFile file)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            try
            {
                var result = await fileService.GenerateBlobSasUrlTempAsync(file);

                return result.IsSuccess
                    ? Ok(new
                    {
                        success = true,
                        data = new
                        {
                            previewUrl = result.Data,
                            message = "Preview URL generated successfully"
                        }
                    })
                    : BadRequest(new { success = false, message = result.Error });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        [HttpPost("files/stamp-text-overwrite")]
        public async Task<IActionResult> StampTextOverwrite([FromBody] StampRequest req)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            try
            {
                if (req == null || req.Stamps == null || req.Stamps.Count == 0)
                    return BadRequest("No stamps.");
                var result = await stampFileService.StampTextAndOverwriteAsync(req);
                if (!result.IsSuccess) return BadRequest(new { success = false, message = result.Errors });
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}
