using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.Email.TemplateService;
using Project.Model.Model.EmailModel; // Đảm bảo namespace này đúng với các model của bạn
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Project.Api.Controllers // Thay đổi namespace này cho phù hợp với project của bạn
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenEmailTemplateGenimiController : ControllerBase
    {
        private readonly IGeminiEmailTemplateService _geminiEmailTemplateService;
        private readonly ILogger<GenEmailTemplateGenimiController> _logger;

        public GenEmailTemplateGenimiController(
            IGeminiEmailTemplateService geminiEmailTemplateService,
            ILogger<GenEmailTemplateGenimiController> logger)
        {
            _geminiEmailTemplateService = geminiEmailTemplateService;
            _logger = logger;
        }

        /// <summary>
        /// Tạo một email template HTML mới bằng cách sử dụng Gemini AI.
        /// </summary>
        /// <param name="request">Thông tin yêu cầu để tạo template.</param>
        /// <returns>Kết quả template đã tạo.</returns>
        [HttpPost("generate")]
        [ProducesResponseType(typeof(GeneratedTemplateResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GenerateEmailTemplate([FromBody] GenerateTemplateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Generating email template for subject: {Subject}", request.Subject);
            var result = await _geminiEmailTemplateService.GenerateEmailTemplateAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Email template generated successfully.");
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to generate email template: {ErrorMessage}", result.ErrorMessage);
                return StatusCode(500, result); // Trả về 500 nếu có lỗi nội bộ từ service
            }
        }

        /// <summary>
        /// Cải thiện một email template HTML hiện có bằng cách sử dụng Gemini AI.
        /// </summary>
        /// <param name="request">Thông tin yêu cầu để cải thiện template.</param>
        /// <returns>Kết quả template đã cải thiện.</returns>
        [HttpPost("refine")]
        [ProducesResponseType(typeof(GeneratedTemplateResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> RefineEmailTemplate([FromBody] RefineTemplateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Refining email template for subject: {Subject}", request.CurrentSubject);
            var result = await _geminiEmailTemplateService.RefineTemplateAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Email template refined successfully.");
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to refine email template: {ErrorMessage}", result.ErrorMessage);
                return StatusCode(500, result);
            }
        }

        /// <summary>
        /// Validate một email template HTML để tìm lỗi cú pháp và placeholder.
        /// </summary>
        /// <param name="request">Thông tin yêu cầu để validate HTML.</param>
        /// <returns>Kết quả validation HTML.</returns>
        [HttpPost("validate-html")]
        [ProducesResponseType(typeof(HtmlValidationResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ValidateHtmlTemplate([FromBody] ValidateHtmlRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Validating HTML template.");
            var result = await _geminiEmailTemplateService.ValidateHtmlTemplateAsync(request);

            if (result.IsValid)
            {
                _logger.LogInformation("HTML template is valid.");
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("HTML template validation found errors/warnings.");
                return Ok(result); // Vẫn trả về 200 OK nhưng với IsValid = false và các lỗi/cảnh báo
            }
        }

        /// <summary>
        /// Sửa lỗi trong một email template HTML bằng cách sử dụng Gemini AI.
        /// </summary>
        /// <param name="request">Thông tin yêu cầu để sửa lỗi HTML.</param>
        /// <returns>Kết quả template đã sửa lỗi.</returns>
        [HttpPost("fix-html")]
        [ProducesResponseType(typeof(GeneratedTemplateResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> FixHtmlTemplate([FromBody] FixHtmlRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Attempting to fix HTML template.");
            var result = await _geminiEmailTemplateService.FixHtmlTemplateAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation("HTML template fixed successfully.");
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to fix HTML template: {ErrorMessage}", result.ErrorMessage);
                return StatusCode(500, result);
            }
        }
    }
}
