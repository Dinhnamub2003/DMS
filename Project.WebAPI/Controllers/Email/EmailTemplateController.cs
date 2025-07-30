using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Model.Model.EmailModel;
using Project.Service.Service.Email.TemplateService;
using Project.Shared.Common;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel; // Import ResponseModel

namespace Project.WebAPI.Controllers.Email
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Yêu cầu authentication
    public class EmailTemplateController : ControllerBase
    {
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly ILogger<EmailTemplateController> _logger;

        public EmailTemplateController(
            IEmailTemplateService emailTemplateService,
            ILogger<EmailTemplateController> logger)
        {
            _emailTemplateService = emailTemplateService;
            _logger = logger;
        }

        #region Template Management

        /// <summary>
        /// Tạo mới email template
        /// </summary>
        /// <param name="dto">Thông tin template mới</param>
        /// <returns>Template đã được tạo</returns>
        [HttpPost("create")]
        //[Authorize(Roles = "Admin,EmailManager")]
        public async Task<IActionResult> CreateTemplate([FromBody] CreateEmailTemplateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _emailTemplateService.CreateTemplateAsync(dto);

            if (response.IsSuccess)
            {
                _logger.LogInformation("User {UserId} created email template with keyword: {Keyword}",
                    GetCurrentUserId(), dto.Keyword);
                return Ok(new
                {
                    success = true,
                    message = response.Message,
                    data = response.Data
                });
            }
            else
            {
                _logger.LogError("Error creating email template for user {UserId}: {ErrorMessage}", GetCurrentUserId(), response.Message);
                // If it's a business logic error (e.g., keyword already exists), BadRequest is appropriate.
                // If it's an unexpected system error, StatusCode(500) might be better.
                return BadRequest(new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Cập nhật email template
        /// </summary>
        /// <param name="dto">Thông tin template cần cập nhật</param>
        /// <returns>Template đã được cập nhật</returns>
        [HttpPut("update")]
        //[Authorize(Roles = "Admin,EmailManager")]
        public async Task<IActionResult> UpdateTemplate([FromBody] UpdateEmailTemplateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _emailTemplateService.UpdateTemplateAsync(dto);

            if (response.IsSuccess)
            {
                _logger.LogInformation("User {UserId} updated email template {TemplateId}",
                    GetCurrentUserId(), dto.Id);
                return Ok(new
                {
                    success = true,
                    message = response.Message,
                    data = response.Data
                });
            }
            else
            {
                _logger.LogError("Error updating email template {TemplateId} for user {UserId}: {ErrorMessage}", dto.Id, GetCurrentUserId(), response.Message);
                return BadRequest(new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Xóa email template
        /// </summary>
        /// <param name="id">ID của template cần xóa</param>
        /// <returns>Kết quả xóa</returns>
        [HttpDelete("delete/{id}")]
        //[Authorize(Roles = "Admin,EmailManager")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var response = await _emailTemplateService.DeleteTemplateAsync(id);

            if (response.IsSuccess)
            {
                _logger.LogInformation("User {UserId} deleted email template {TemplateId}",
                    GetCurrentUserId(), id);
                return Ok(new { success = true, message = response.Message });
            }
            else
            {
                _logger.LogError("Error deleting email template {TemplateId} for user {UserId}: {ErrorMessage}", id, GetCurrentUserId(), response.Message);
                // If template not found, it's a business error, so BadRequest or NotFound is appropriate.
                // If it's a general system error, StatusCode(500) might be better.
                return NotFound(new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Lấy thông tin email template theo ID
        /// </summary>
        /// <param name="id">ID của template</param>
        /// <returns>Thông tin template</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTemplateById(int id)
        {
            var response = await _emailTemplateService.GetTemplateByIdAsync(id);

            if (response.IsSuccess)
            {
                if (response.Data != null)
                {
                    return Ok(new { success = true, data = response.Data });
                }
                else
                {
                    // Service returned success but data is null, implying not found
                    return NotFound(new { success = false, message = response.Message ?? "Không tìm thấy template." });
                }
            }
            else
            {
                _logger.LogError("Error getting email template {TemplateId}: {ErrorMessage}", id, response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Lấy thông tin email template theo keyword
        /// </summary>
        /// <param name="keyword">Keyword của template</param>
        /// <returns>Thông tin template</returns>
        [HttpGet("by-keyword/{keyword}")]
        public async Task<IActionResult> GetTemplateByKeyword(string keyword)
        {
            var response = await _emailTemplateService.GetTemplateByKeywordAsync(keyword);

            if (response.IsSuccess)
            {
                if (response.Data != null)
                {
                    return Ok(new { success = true, data = response.Data });
                }
                else
                {
                    // Service returned success but data is null, implying not found
                    return NotFound(new { success = false, message = response.Message ?? "Không tìm thấy template." });
                }
            }
            else
            {
                _logger.LogError("Error getting email template by keyword {Keyword}: {ErrorMessage}", keyword, response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả email template
        /// </summary>
        /// <param name="includeInactive">Có bao gồm template không active hay không</param>
        /// <returns>Danh sách template</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTemplates([FromQuery] bool includeInactive = false)
        {
            var response = await _emailTemplateService.GetAllTemplatesAsync(includeInactive);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    data = response.Data,
                    total = response.Data?.Count ?? 0, // Handle null data
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error getting all email templates: {ErrorMessage}", response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        #endregion

        #region Email Operations

        /// <summary>
        /// Gửi email sử dụng template
        /// </summary>
        /// <param name="request">Thông tin gửi email</param>
        /// <returns>ID của email request đã tạo</returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate placeholders - this logic is still valid at controller level
            if (request.Parameters != null)
            {
                var validationResponse = await _emailTemplateService.ValidatePlaceholdersAsync(
                    request.TemplateKeyword, request.Parameters);

                if (!validationResponse.IsSuccess || !validationResponse.Data) // If validation failed or data is false
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = validationResponse.Message ?? "Thiếu thông tin bắt buộc cho template."
                    });
                }
            }

            var response = await _emailTemplateService.SendEmailAsync(request);

            if (response.IsSuccess)
            {
                _logger.LogInformation("User {UserId} sent email using template {Template}, EmailId: {EmailId}",
                    GetCurrentUserId(), request.TemplateKeyword, response.Data);

                return Ok(new
                {
                    success = true,
                    message = response.Message,
                    emailId = response.Data
                });
            }
            else
            {
                _logger.LogError("Error sending email with template {Template} for user {UserId}: {ErrorMessage}", request.TemplateKeyword, GetCurrentUserId(), response.Message);
                return BadRequest(new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Gửi email hàng loạt sử dụng template
        /// </summary>
        /// <param name="requests">Danh sách thông tin gửi email</param>
        /// <returns>Danh sách ID của email request đã tạo</returns>
        [HttpPost("send-bulk")]
        //[Authorize(Roles = "Admin,EmailManager")]
        public async Task<IActionResult> SendBulkEmail([FromBody] List<EmailRequestDto> requests)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (requests == null || requests.Count == 0)
            {
                return BadRequest(new { success = false, message = "Danh sách email không được rỗng." });
            }

            var response = await _emailTemplateService.SendBulkEmailAsync(requests);

            if (response.IsSuccess)
            {
                _logger.LogInformation("User {UserId} sent {Count} bulk emails, Success: {SuccessCount}",
                    GetCurrentUserId(), requests.Count, response.Data?.Count ?? 0);

                return Ok(new
                {
                    success = true,
                    message = response.Message,
                    emailIds = response.Data,
                    totalRequested = requests.Count,
                    totalSuccess = response.Data?.Count ?? 0
                });
            }
            else
            {
                _logger.LogError("Error sending bulk emails for user {UserId}: {ErrorMessage}", GetCurrentUserId(), response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Xem trước email với template và parameters
        /// </summary>
        /// <param name="preview">Thông tin xem trước</param>
        /// <returns>Nội dung email sau khi xử lý</returns>
        [HttpPost("preview")]
        public async Task<IActionResult> PreviewEmail([FromBody] PreviewEmailDto preview)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _emailTemplateService.PreviewEmailAsync(preview);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    data = response.Data,
                    hasMissingParameters = response.Data?.MissingParameters?.Count > 0, // Handle null data
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error previewing email template {TemplateId}: {ErrorMessage}", preview.TemplateId, response.Message);
                return BadRequest(new { success = false, message = response.Message });
            }
        }

        #endregion

        #region Placeholder Operations

        /// <summary>
        /// Lấy danh sách placeholders có sẵn cho template
        /// </summary>
        /// <param name="keyword">Keyword của template</param>
        /// <returns>Danh sách placeholders</returns>
        [HttpGet("placeholders/{keyword}")]
        public async Task<IActionResult> GetAvailablePlaceholders(string keyword)
        {
            var response = await _emailTemplateService.GetAvailablePlaceholdersForTemplateAsync(keyword);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    data = response.Data,
                    total = response.Data?.Count ?? 0, // Handle null data
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error getting placeholders for template {Keyword}: {ErrorMessage}", keyword, response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của parameters cho template
        /// </summary>
        /// <param name="keyword">Keyword của template</param>
        /// <param name="parameters">Parameters cần kiểm tra</param>
        /// <returns>Kết quả kiểm tra</returns>
        [HttpPost("validate-placeholders/{keyword}")]
        public async Task<IActionResult> ValidatePlaceholders(string keyword, [FromBody] Dictionary<string, object> parameters)
        {
            var response = await _emailTemplateService.ValidatePlaceholdersAsync(keyword, parameters);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    isValid = response.Data,
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error validating placeholders for template {Keyword}: {ErrorMessage}", keyword, response.Message);
                return StatusCode(500, new { success = false, message = response.Message });
            }
        }

        #endregion

        #region Private Helper Methods

        private int GetCurrentUserId()
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId")?.Value ??
                                 User.FindFirst("sub")?.Value ??
                                 User.FindFirst("id")?.Value;

                if (int.TryParse(userIdClaim, out int userId))
                {
                    return userId;
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private string GetCurrentUserName()
        {
            try
            {
                return User.FindFirst("name")?.Value ??
                       User.FindFirst("username")?.Value ??
                       User.Identity?.Name ??
                       "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private string GetCurrentUserEmail()
        {
            try
            {
                return User.FindFirst("email")?.Value ?? "";
            }
            catch
            {
                return "";
            }
        }

        private bool IsCurrentUserAdmin()
        {
            try
            {
                return User.IsInRole("Admin") ||
                       User.IsInRole("EmailManager") ||
                       User.IsInRole("SystemAdmin");
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
