using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Service.Service.Email.QueueService;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel; // Import ResponseModel

namespace Project.WebAPI.Controllers.Email
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmailQueueController : ControllerBase
    {
        private readonly IEmailQueueService _emailQueueService;
        private readonly ILogger<EmailQueueController> _logger;

        public EmailQueueController(
            IEmailQueueService emailQueueService,
            ILogger<EmailQueueController> logger)
        {
            _emailQueueService = emailQueueService;
            _logger = logger;
        }

        /// <summary>
        /// Xử lý email đang chờ trong hàng đợi (thường được gọi bởi background service)
        /// </summary>
        /// <returns>Kết quả xử lý</returns>
        [HttpPost("process")]
        [Authorize(Roles = "Admin,System")]
        public async Task<IActionResult> ProcessPendingEmails()
        {
            _logger.LogInformation("User {UserId} manually triggered email queue processing",
                GetCurrentUserId());

            var response = await _emailQueueService.ProcessPendingEmailsAsync();

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error processing pending emails: {ErrorMessage}", response.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = response.Message
                });
            }
        }

        /// <summary>
        /// Lấy số lượng email đang chờ xử lý
        /// </summary>
        /// <returns>Số lượng email pending</returns>
        [HttpGet("pending-count")]
        public async Task<IActionResult> GetPendingEmailCount()
        {
            var response = await _emailQueueService.GetPendingEmailCountAsync();

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    pendingCount = response.Data,
                    message = response.Message ?? $"Có {response.Data} email đang chờ xử lý."
                });
            }
            else
            {
                _logger.LogError("Error getting pending email count: {ErrorMessage}", response.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = response.Message
                });
            }
        }

        /// <summary>
        /// Thử gửi lại email bị lỗi
        /// </summary>
        /// <param name="emailId">ID của email cần gửi lại</param>
        /// <returns>Kết quả retry</returns>
        [HttpPost("retry/{emailId}")]
        [Authorize(Roles = "Admin,EmailManager")]
        public async Task<IActionResult> RetryFailedEmail(int emailId)
        {
            _logger.LogInformation("User {UserId} retried failed email {EmailId}",
                GetCurrentUserId(), emailId);

            var response = await _emailQueueService.RetryFailedEmailAsync(emailId);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error retrying failed email {EmailId}: {ErrorMessage}", emailId, response.Message);
                // Depending on the specific error, you might return BadRequest or StatusCode(500)
                // If the service already handles "not found" or "not in failed state" as non-success, BadRequest is appropriate.
                return BadRequest(new // Or StatusCode(500) if it's a server-side error
                {
                    success = false,
                    message = response.Message
                });
            }
        }

        /// <summary>
        /// Lấy lịch sử gửi email
        /// </summary>
        /// <param name="pageNumber">Số trang (mặc định 1)</param>
        /// <param name="pageSize">Kích thước trang (mặc định 20)</param>
        /// <returns>Danh sách lịch sử email</returns>
        [HttpGet("history")]
        public async Task<IActionResult> GetEmailHistory(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            // Input validation for pageNumber and pageSize can be done here or in the service
            // For now, let's keep it consistent with the previous version
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100; // Giới hạn tối đa

            var response = await _emailQueueService.GetEmailHistoryAsync(pageNumber, pageSize);

            if (response.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    data = response.Data,
                    pageNumber = pageNumber,
                    pageSize = pageSize,
                    totalItems = response.Data?.Count ?? 0, // Use null-conditional operator
                    message = response.Message
                });
            }
            else
            {
                _logger.LogError("Error getting email history: {ErrorMessage}", response.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = response.Message
                });
            }
        }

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

        #endregion
    }
}
