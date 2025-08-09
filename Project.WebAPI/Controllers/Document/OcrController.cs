using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.OrcManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Document
{

    [ApiController]
    [Route("api/[controller]")]

    public class OcrController(IWebHostEnvironment env, OcrService ocrService, GeminiMetadataService ai) : ControllerBase
    {
        private readonly IWebHostEnvironment _env = env;
        private readonly OcrService _ocrService = ocrService;
        private readonly GeminiMetadataService _ai = ai;
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpPost("extract-text")]
        public async Task<IActionResult> ExtractText(IFormFile file)
        {
            if (UserId <= 0)
            {

                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (file == null || file.Length == 0)
                return BadRequest("Vui lòng chọn tệp cần xử lý.");

            var ext = Path.GetExtension(file.FileName);
            if (!_ocrService.IsSupportedFileExtension(ext))
                return BadRequest("Chỉ hỗ trợ file PDF và hình ảnh (png, jpg, jpeg, bmp, tiff)");

            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ext);
            await using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                // Chỉ OCR phần đầu văn bản
                var headerText = await _ocrService.ExtractHeaderTextAsync(tempPath);

                // Nhận diện có phải công văn không
                if (!await _ai.IsLikelyOfficialDocument(headerText))
                    return BadRequest("Tệp tải lên không phải là công văn hành chính.");

                // Trích xuất metadata bằng Gemini hoặc fallback thủ công
                MetadataResultModel metadata;
                try
                {
                    metadata = await _ai.ExtractMetadataAsync(headerText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fallback ParseMetadata do lỗi Gemini: {ex.Message}");
                    metadata = _ocrService.ParseMetadata(headerText);
                }

                return Ok(metadata);
            }
            finally
            {
                System.IO.File.Delete(tempPath);
            }
        }

        [HttpPost("summary-text")]
        public async Task<IActionResult> SummaryText(IFormFile file)
        {
            if (UserId <= 0)
            {

                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (file == null || file.Length == 0)
                return BadRequest("Vui lòng chọn tệp cần xử lý.");

            var ext = Path.GetExtension(file.FileName);
            if (!_ocrService.IsSupportedFileExtension(ext))
                return BadRequest("Chỉ hỗ trợ file PDF và hình ảnh (png, jpg, jpeg, bmp, tiff)");

            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ext);
            await using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                // Chỉ OCR phần đầu văn bản
                var fullText = await _ocrService.ScanFullTextAsync(tempPath);

                // Nhận diện có phải công văn không
                if (!await _ai.IsLikelyOfficialDocument(fullText))
                    return BadRequest("Tệp tải lên không phải là công văn hành chính.");

                // Trích xuất metadata bằng Gemini hoặc fallback thủ công
                SummaryResultModel metadata;
                 metadata = await _ai.SummaryDocument(fullText);
                if (metadata == null || string.IsNullOrWhiteSpace(metadata.SummaryDocument))
                {
                    Console.WriteLine("Fallback ParseMetadata do lỗi Gemini");
                }
                return Ok(metadata.SummaryDocument);
            }
            finally
            {
                System.IO.File.Delete(tempPath);
            }
        }

    }

}
