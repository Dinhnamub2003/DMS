using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using System.Text.Json;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel;
using Project.Model.Model.EmailModel; // Import ResponseModel

namespace Project.Service.Service.Email.QueueService
{
    public class EmailQueueService : IEmailQueueService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailQueueService> _logger;
        private readonly int _maxRetryCount;
        private readonly int _batchSize;

        public EmailQueueService(
            IUnitOfWork unitOfWork,
            IEmailSender emailSender,
            IConfiguration configuration,
            ILogger<EmailQueueService> logger)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
            _maxRetryCount = configuration.GetValue<int>("Email:MaxRetryCount", 3);
            _batchSize = configuration.GetValue<int>("Email:BatchSize", 50);
        }

        public async Task<ResponseModel> ProcessPendingEmailsAsync()
        {
            try
            {
                var pendingEmails = await _unitOfWork.EmailRequestQueueRepository
                    .GetEmailRequestQueueToSend(_maxRetryCount);

                if (!pendingEmails.Any())
                {
                    _logger.LogInformation("No pending emails to process.");
                    return ResponseModel.Success("Không có email đang chờ để xử lý.");
                }

                _logger.LogInformation("Processing {Count} pending emails", pendingEmails.Count);

                // Process in batches
                var batches = pendingEmails
                    .Select((email, index) => new { email, index })
                    .GroupBy(x => x.index / _batchSize)
                    .Select(g => g.Select(x => x.email).ToList());

                foreach (var batch in batches)
                {
                    await ProcessEmailBatchAsync(batch);
                }

                return ResponseModel.Success("Hoàn tất xử lý email đang chờ.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing pending emails");
                return ResponseModel.Error($"Lỗi khi xử lý email đang chờ: {ex.Message}");
            }
        }

        private async Task ProcessEmailBatchAsync(List<EmailRequestQueue> emails)
        {
            var successIds = new List<int>();
            var failedIds = new List<int>();

            foreach (var email in emails)
            {
                try
                {
                    // Check if scheduled time has passed
                    if (email.ExpectedSendTime.HasValue && email.ExpectedSendTime > DateTime.Now)
                    {
                        // Skip for now, will be processed in next run
                        continue;
                    }

                    await SendEmailInternalAsync(email); // Renamed to avoid confusion with public SendEmailAsync
                    successIds.Add(email.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send email {Id}", email.Id);
                    failedIds.Add(email.Id);
                }
            }

            // Update statuses
            if (successIds.Any())
            {
                await _unitOfWork.EmailRequestQueueRepository.UpdateSendSuccessEmails(successIds);
                _logger.LogInformation("Successfully sent {Count} emails", successIds.Count);
            }

            if (failedIds.Any())
            {
                await _unitOfWork.EmailRequestQueueRepository.UpdateSendFailedEmails(failedIds);
                _logger.LogWarning("Failed to send {Count} emails", failedIds.Count);
            }
        }

        private async Task SendEmailInternalAsync(EmailRequestQueue email)
        {
            var toEmails = ParseEmailList(email.ToList);

            if (!toEmails.Any())
            {
                _logger.LogWarning("Email {Id} has no recipient email addresses. Skipping.", email.Id);
                // We don't throw here to allow the batch processing to continue
                // The status will be updated to failed by the caller if an exception is caught
                return;
            }

            List<AttachmentInfo> attachments = null;
            if (!string.IsNullOrEmpty(email.AttachmentsJson))
            {
                try
                {
                    // Deserialize chuỗi JSON thành danh sách AttachmentInfo
                    attachments = JsonSerializer.Deserialize<List<AttachmentInfo>>(email.AttachmentsJson);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize attachments for email {Id}. Sending without attachments.", email.Id);
                    // Nếu có lỗi deserialize, bạn có thể chọn gửi email mà không có tệp đính kèm
                    // hoặc đánh dấu email là thất bại tùy thuộc vào logic nghiệp vụ.
                    attachments = null;
                }
            }

            // Gửi email cho từng người nhận, truyền kèm danh sách tệp đính kèm
            foreach (var toEmail in toEmails)
            {
                // Đảm bảo phương thức SendEmailAsync của IEmailSender có tham số attachments
                await _emailSender.SendEmailAsync(toEmail, email.Subject, email.MsgBody, attachments);
            }

            // Handle CC and BCC if needed
            // Note: The current IEmailSender interface only supports single recipient
            // You may need to extend it to support CC/BCC
        }

        private List<string> ParseEmailList(string emailList)
        {
            if (string.IsNullOrWhiteSpace(emailList))
                return new List<string>();

            return emailList
                .Split(new[] { EmailTemplate.DELIMITER }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim())
                .Where(e => !string.IsNullOrEmpty(e))
                .ToList();
        }

        public async Task<ResponseModel<int>> GetPendingEmailCountAsync()
        {
            try
            {
                var pendingEmails = await _unitOfWork.EmailRequestQueueRepository
                    .GetEmailRequestQueueToSend(_maxRetryCount);
                return ResponseModel<int>.Success(pendingEmails.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending email count");
                return ResponseModel<int>.Error($"Lỗi khi lấy số lượng email đang chờ: {ex.Message}");
            }
        }

        public async Task<ResponseModel<bool>> RetryFailedEmailAsync(int emailId)
        {
            try
            {
                var email = await _unitOfWork.EmailRequestQueueRepository.GetByIdAsync(emailId);

                if (email == null)
                {
                    return ResponseModel<bool>.Error($"Email với ID {emailId} không tồn tại.");
                }

                if (email.Status != EmailRequestStatus.SENT_FAIL)
                {
                    return ResponseModel<bool>.Error($"Email với ID {emailId} không ở trạng thái thất bại để thử lại.");
                }

                email.Status = EmailRequestStatus.PENDING;
                email.NumberOfTimeRetried = 0; // Reset retry count for a fresh attempt
                _unitOfWork.EmailRequestQueueRepository.Update(email);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Email {Id} status changed to PENDING for retry.", emailId);
                return ResponseModel<bool>.Success(true, "Email đã được đặt lại trạng thái chờ để thử lại.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrying failed email {Id}", emailId);
                return ResponseModel<bool>.Error($"Lỗi khi thử lại email: {ex.Message}");
            }
        }

        public async Task<ResponseModel<List<EmailRequestQueue>>> GetEmailHistoryAsync(int pageNumber, int pageSize)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10; // Default or minimum page size

                var emails = await _unitOfWork.EmailRequestQueueRepository.GetQueryAsync();

                var pagedEmails = emails
                    .OrderByDescending(e => e.RequestTime)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return ResponseModel<List<EmailRequestQueue>>.Success(pagedEmails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting email history for page {PageNumber} with size {PageSize}", pageNumber, pageSize);
                return ResponseModel<List<EmailRequestQueue>>.Error($"Lỗi khi lấy lịch sử email: {ex.Message}");
            }
        }
    }
}
