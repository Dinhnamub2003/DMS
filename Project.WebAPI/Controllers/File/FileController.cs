using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.FileUploadManager;

namespace Project.WebAPI.Controllers.File
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController(IFileService fileService) : ControllerBase
    {
        [HttpPost("files/{fileId}/upload-version")]
        public async Task<IActionResult> UploadFileVersion(int fileId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "File không hợp lệ." });

            var result = await fileService.AddNewFileVersionAsync(fileId, file);

            return result.IsSuccess
                ? Ok(new { success = true, message = "Tạo phiên bản mới thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }


        [HttpGet("documents/{documentId}/latest-files")]
        public async Task<IActionResult> GetLatestFiles(int documentId, [FromQuery] bool isRelated)
        {
            try
            {
                var result = await fileService.GetLatestFilesByDocumentAsync(documentId, isRelated);

                return result.IsSuccess
                         ? Ok(new { success = true, data = result.Data })
                         : BadRequest(new { success = false, message = result.Error });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Lỗi server: {ex.Message}" });
            }
         
        }

        [HttpGet("documents/{documentId}/files/versions")]
        public async Task<IActionResult> GetFileVersions([FromRoute] int documentId, [FromQuery] bool isRelated)
        {
            try
            {
                var result = await fileService.GetFileVersionsByDocumentAndType(documentId, isRelated);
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
            var result = await fileService.DeleteFileFromBlobAsync(blobName);
            return result.IsSuccess
                ? Ok(new { success = true, message = "Xóa file khỏi blob thành công." })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
