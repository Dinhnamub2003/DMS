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
        IUnitOfWork unitOfWork,
        IFileService fileService,
        EncryptionService encryptionService) : ControllerBase
    {
  

        [HttpGet("download-decrypted/{fileId}")]
        public async Task<IActionResult> DownloadDecryptedFile(int fileId)
        {
            var file = await unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
            if (file == null)
                return NotFound("File not found");

            try
            {
                var (content, contentType, fileName) = await fileService.DownloadDecryptedFileAsync(file, encryptionService);
                return File(content, contentType, fileName);
            }
            catch
            {
                return StatusCode(500, "Error when decrypted file");
            }
        }

        



    }
}
