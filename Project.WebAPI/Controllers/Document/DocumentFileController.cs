using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using System.Threading.Tasks;
using Project.Business.Infrastructure;

namespace Project.WebAPI.Controllers.Document
{
    [ApiController]
    [Route("api/files")]
    public class DocumentFileController(
        IFileService _fileService, IEncryptService _encryptService, IUnitOfWork _unitOfWork) : ControllerBase
    {


        [HttpGet("download-decrypted/{fileId}")]
        public async Task<IActionResult> DownloadDecryptedFile(int fileId)
        {
            try
            {
                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);

                if (file == null)
                    return NotFound("Không tìm thấy thông tin file.");

                var (content, contentType, fileName) = await _fileService.DownloadDecryptedFileAsync(file, (EncryptionService)_encryptService);

                return File(content, contentType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tải file: {ex.Message}");
            }
        }

        [HttpGet("download-encrypted")]
        public async Task<IActionResult> DownloadEncryptedFile([FromQuery] string blobName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(blobName))
                    return BadRequest("Thiếu thông tin tên blob.");

                var encryptedBytes = await _fileService.DownloadEncryptedFileAsync(blobName);

                // Trả về file nhị phân (application/octet-stream)
                return File(encryptedBytes, "application/octet-stream", $"{blobName}");
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tải file mã hóa: {ex.Message}");
            }
        }
        [HttpGet("download-decrypted-link/{fileId}")]
        public async Task<IActionResult> DownloadDecryptedFileLink(int fileId)
        {
            try
            {
                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);

                if (file == null)
                    return NotFound("Không tìm thấy thông tin file.");

                var sasUrl = await _fileService.GetDecryptedFileSasUrlAsync(file, (EncryptionService)_encryptService);

                return Ok(new { url = sasUrl });
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tạo link tải file: {ex.Message}");
            }
        }




    }
}
