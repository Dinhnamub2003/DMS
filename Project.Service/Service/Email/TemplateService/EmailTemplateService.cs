using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Microsoft.AspNetCore.Http;
using Project.Model.Model.EmailModel;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel; // Đảm bảo import ResponseModel

namespace Project.Service.Service.Email.TemplateService
{




    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EmailTemplateService> _logger;
        private readonly string _currentUser;
        private static readonly Regex PlaceholderRegex = new Regex(@"\{\{([^}]+)\}\}", RegexOptions.Compiled);

        public EmailTemplateService(
            IUnitOfWork unitOfWork,
            ILogger<EmailTemplateService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _currentUser = httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System";
        }










        #region Template Management

        public async Task<ResponseModel<EmailTemplateDto>> CreateTemplateAsync(CreateEmailTemplateDto dto)
        {
            try
            {
                // Check duplicate keyword
                var existing = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateByKeyword(dto.Keyword);
                if (existing != null)
                {
                    _logger.LogWarning("Attempted to create duplicate email template with keyword: {Keyword}", dto.Keyword);
                    return ResponseModel<EmailTemplateDto>.Error($"Template với keyword '{dto.Keyword}' đã tồn tại.");
                }

                var template = new EmailTemplate
                {
                    Keyword = dto.Keyword,
                    Name = dto.Name,
                    Description = dto.Description,
                    Subject = dto.Subject,
                    ToList = dto.ToList,
                    CcList = dto.CcList,
                    BccList = dto.BccList,
                    MsgBody = dto.MsgBody,
                    IsHtml = dto.IsHtml,
                    Retry = dto.Retry,
                    AvailablePlaceholders = JsonSerializer.Serialize(dto.AvailablePlaceholders ?? new List<PlaceholderInfo>()),
                    CreatedBy = _currentUser,
                    CreatedDate = DateTime.Now,
                     ModifiedBy = _currentUser, // Thêm dòng này
                    ModifiedDate = DateTime.Now // Thêm dòng này
                };

                _unitOfWork.EmailTemplateRepository.Add(template);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Created email template with keyword: {Keyword}", dto.Keyword);

                return ResponseModel<EmailTemplateDto>.Success(MapToDto(template), "Tạo template thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating email template");
                return ResponseModel<EmailTemplateDto>.Error($"Lỗi khi tạo template: {ex.Message}");
            }
        }

        public async Task<ResponseModel<EmailTemplateDto>> UpdateTemplateAsync(UpdateEmailTemplateDto dto)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetByIdAsync(dto.Id);
                if (template == null)
                {
                    _logger.LogWarning("Attempted to update non-existent email template with ID: {Id}", dto.Id);
                    return ResponseModel<EmailTemplateDto>.Error($"Template với ID {dto.Id} không tồn tại.");
                }

                // Check duplicate keyword if changed
                if (template.Keyword != dto.Keyword)
                {
                    var duplicate = await _unitOfWork.EmailTemplateRepository.CheckDuplicatedKeyword(dto.Id, dto.Keyword);
                    if (duplicate != null)
                    {
                        _logger.LogWarning("Attempted to update email template {Id} with duplicate keyword: {Keyword}", dto.Id, dto.Keyword);
                        return ResponseModel<EmailTemplateDto>.Error($"Template với keyword '{dto.Keyword}' đã tồn tại.");
                    }
                }

                // Update properties
                template.Keyword = dto.Keyword;
                template.Name = dto.Name;
                template.Description = dto.Description;
                template.Subject = dto.Subject;
                template.ToList = dto.ToList;
                template.CcList = dto.CcList;
                template.BccList = dto.BccList;
                template.MsgBody = dto.MsgBody;
                template.IsHtml = dto.IsHtml;
                template.Retry = dto.Retry;
                template.IsActive = dto.IsActive;
                template.AvailablePlaceholders = JsonSerializer.Serialize(dto.AvailablePlaceholders ?? new List<PlaceholderInfo>());
                template.ModifiedBy = _currentUser;
                template.ModifiedDate = DateTime.Now;

                _unitOfWork.EmailTemplateRepository.Update(template);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Updated email template with ID: {Id}", dto.Id);

                return ResponseModel<EmailTemplateDto>.Success(MapToDto(template), "Cập nhật template thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating email template with ID: {Id}", dto.Id);
                return ResponseModel<EmailTemplateDto>.Error($"Lỗi khi cập nhật template: {ex.Message}");
            }
        }

        public async Task<ResponseModel> DeleteTemplateAsync(int id)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetByIdAsync(id);
                if (template == null)
                {
                    _logger.LogWarning("Attempted to delete non-existent email template with ID: {Id}", id);
                    return ResponseModel.Error($"Template với ID {id} không tồn tại.");
                }

                _unitOfWork.EmailTemplateRepository.Delete(template);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Deleted email template with ID: {Id}", id);

                return ResponseModel.Success("Xóa template thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting email template with ID: {Id}", id);
                return ResponseModel.Error($"Lỗi khi xóa template: {ex.Message}");
            }
        }

        public async Task<ResponseModel<EmailTemplateDto>> GetTemplateByIdAsync(int id)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateById(id);
                if (template == null)
                {
                    return ResponseModel<EmailTemplateDto>.Error($"Không tìm thấy template với ID {id}.");
                }
                return ResponseModel<EmailTemplateDto>.Success(MapToDto(template));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting email template by ID: {Id}", id);
                return ResponseModel<EmailTemplateDto>.Error($"Lỗi khi lấy thông tin template: {ex.Message}");
            }
        }

        public async Task<ResponseModel<EmailTemplateDto>> GetTemplateByKeywordAsync(string keyword)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateByKeyword(keyword);
                if (template == null)
                {
                    return ResponseModel<EmailTemplateDto>.Error($"Không tìm thấy template với keyword '{keyword}'.");
                }
                return ResponseModel<EmailTemplateDto>.Success(MapToDto(template));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting email template by keyword: {Keyword}", keyword);
                return ResponseModel<EmailTemplateDto>.Error($"Lỗi khi lấy thông tin template: {ex.Message}");
            }
        }

        public async Task<ResponseModel<List<EmailTemplateDto>>> GetAllTemplatesAsync(bool includeInactive = false)
        {
            try
            {
                var templatesQuery = await _unitOfWork.EmailTemplateRepository.GetQueryAsync(); // Giả định trả về IQueryable

                var templates = templatesQuery.AsEnumerable(); // Chuyển sang IEnumerable để lọc trên bộ nhớ nếu cần

                if (!includeInactive)
                {
                    templates = templates.Where(t => t.IsActive);
                }

                return ResponseModel<List<EmailTemplateDto>>.Success(templates.Select(MapToDto).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all email templates");
                return ResponseModel<List<EmailTemplateDto>>.Error($"Lỗi khi lấy danh sách template: {ex.Message}");
            }
        }

        #endregion













        #region Email Operations

        public async Task<ResponseModel<int>> SendEmailAsync(EmailRequestDto request)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateByKeyword(request.TemplateKeyword);
                if (template == null || !template.IsActive)
                {
                    _logger.LogWarning("Attempted to send email with non-existent or inactive template: {TemplateKeyword}", request.TemplateKeyword);
                    return ResponseModel<int>.Error($"Template '{request.TemplateKeyword}' không tồn tại hoặc không active.");
                }

                // Process template with parameters
                var processedEmail = ProcessTemplate(template, request.Parameters);

                // Create email request
                var emailRequest = new EmailRequestQueue
                {
                    Subject = processedEmail.Subject,
                    MsgBody = processedEmail.Body,
                    ToList = string.IsNullOrEmpty(request.OverrideToList) ? processedEmail.ToList : request.OverrideToList,
                    CcList = string.IsNullOrEmpty(request.OverrideCcList) ? processedEmail.CcList : request.OverrideCcList,
                    BccList = string.IsNullOrEmpty(request.OverrideBccList) ? processedEmail.BccList : request.OverrideBccList,
                    RequestTime = DateTime.Now,
                    ExpectedSendTime = request.ScheduledTime,
                    IsHtml = template.IsHtml,
                    Retry = template.Retry,
                    Status = EmailRequestStatus.PENDING,
                    AttachmentsJson = request.Attachments != null && request.Attachments.Any()
                                      ? JsonSerializer.Serialize(request.Attachments)
                                      : null
                };

                _unitOfWork.EmailRequestQueueRepository.Add(emailRequest);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Created email request {Id} for template {Template}",
                    emailRequest.Id, request.TemplateKeyword);

                return ResponseModel<int>.Success(emailRequest.Id, "Email đã được thêm vào hàng đợi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email with template {Template}", request.TemplateKeyword);
                return ResponseModel<int>.Error($"Lỗi khi gửi email: {ex.Message}");
            }
        }






        public async Task<ResponseModel<List<int>>> SendBulkEmailAsync(List<EmailRequestDto> requests)
        {
            var emailIds = new List<int>();
            var errors = new List<string>();

            foreach (var request in requests)
            {
                try
                {

                    var result = await SendEmailAsync(request);

                    if (result.IsSuccess)
                    {
                        emailIds.Add(result.Data);
                    }
                    else
                    {
                        errors.Add($"Failed to send email for template '{request.TemplateKeyword}': {result.Message}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error sending bulk email for template {Template}", request.TemplateKeyword);
                    errors.Add($"Unhandled error for template '{request.TemplateKeyword}': {ex.Message}");
                }
            }

            if (errors.Any())
            {
                // If there are errors, return a partial success with errors or a full error depending on desired behavior
                // Here, I'm returning success with a message about partial success and a list of errors.
                return ResponseModel<List<int>>.Success(emailIds, $"Đã gửi thành công {emailIds.Count}/{requests.Count} email. Có lỗi xảy ra với một số email: {string.Join("; ", errors)}");
            }

            return ResponseModel<List<int>>.Success(emailIds, "Đã gửi tất cả email thành công.");
        }




        public async Task<ResponseModel<EmailPreviewResult>> PreviewEmailAsync(PreviewEmailDto preview)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetByIdAsync(preview.TemplateId);
                if (template == null)
                {
                    return ResponseModel<EmailPreviewResult>.Error($"Template với ID {preview.TemplateId} không tồn tại.");
                }

                var processedEmail = ProcessTemplate(template, preview.Parameters);

                return ResponseModel<EmailPreviewResult>.Success(new EmailPreviewResult
                {
                    Subject = processedEmail.Subject,
                    Body = processedEmail.Body,
                    ToList = processedEmail.ToList,
                    CcList = processedEmail.CcList,
                    BccList = processedEmail.BccList,
                    MissingParameters = processedEmail.MissingParameters
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error previewing email for template ID: {TemplateId}", preview.TemplateId);
                return ResponseModel<EmailPreviewResult>.Error($"Lỗi khi xem trước email: {ex.Message}");
            }
        }

        #endregion









        #region Placeholder Operations

        public async Task<ResponseModel<List<PlaceholderInfo>>> GetAvailablePlaceholdersForTemplateAsync(string keyword)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateByKeyword(keyword);
                if (template == null)
                {
                    return ResponseModel<List<PlaceholderInfo>>.Success(new List<PlaceholderInfo>(), $"Không tìm thấy template với keyword '{keyword}'.");
                }

                if (string.IsNullOrEmpty(template.AvailablePlaceholders))
                {
                    return ResponseModel<List<PlaceholderInfo>>.Success(new List<PlaceholderInfo>(), "Template không có placeholders nào được định nghĩa.");
                }

                try
                {
                    var placeholders = JsonSerializer.Deserialize<List<PlaceholderInfo>>(template.AvailablePlaceholders)
                        ?? new List<PlaceholderInfo>();
                    return ResponseModel<List<PlaceholderInfo>>.Success(placeholders);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Error deserializing placeholders for template {Keyword}", keyword);
                    return ResponseModel<List<PlaceholderInfo>>.Error($"Lỗi khi đọc thông tin placeholders của template: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting placeholders for template {Keyword}", keyword);
                return ResponseModel<List<PlaceholderInfo>>.Error($"Lỗi hệ thống khi lấy danh sách placeholders: {ex.Message}");
            }
        }

        public async Task<ResponseModel<bool>> ValidatePlaceholdersAsync(string templateKeyword, Dictionary<string, object> parameters)
        {
            try
            {
                var template = await _unitOfWork.EmailTemplateRepository.GetEmailTemplateByKeyword(templateKeyword);
                if (template == null)
                {
                    return ResponseModel<bool>.Success(false, $"Không tìm thấy template với keyword '{templateKeyword}'.");
                }

                var placeholdersInContent = ExtractPlaceholders(template.Subject + " " + template.MsgBody);
                var availablePlaceholdersResult = await GetAvailablePlaceholdersForTemplateAsync(templateKeyword);

                if (!availablePlaceholdersResult.IsSuccess)
                {
                    return ResponseModel<bool>.Error($"Không thể lấy thông tin placeholders: {availablePlaceholdersResult.Message}");
                }

                var availablePlaceholders = availablePlaceholdersResult.Data;
                var requiredPlaceholders = availablePlaceholders.Where(p => p.IsRequired).Select(p => p.Key).ToList();

                // Check if all required placeholders are provided
                foreach (var required in requiredPlaceholders)
                {
                    if (!parameters.ContainsKey(required) || parameters[required] == null)
                    {
                        return ResponseModel<bool>.Success(false, $"Thiếu parameter bắt buộc: '{required}'.");
                    }
                }

                return ResponseModel<bool>.Success(true, "Parameters hợp lệ.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating placeholders for template {Keyword}", templateKeyword);
                return ResponseModel<bool>.Error($"Lỗi hệ thống khi kiểm tra parameters: {ex.Message}");
            }
        }

        #endregion

        #region Private Methods

        private ProcessedEmail ProcessTemplate(EmailTemplate template, Dictionary<string, object> parameters)
        {
            var result = new ProcessedEmail
            {
                Subject = template.Subject,
                Body = template.MsgBody,
                ToList = template.ToList,
                CcList = template.CcList,
                BccList = template.BccList,
                MissingParameters = new List<string>()
            };

            if (parameters == null || parameters.Count == 0)
            {
                // Nếu không có parameters, tất cả placeholders sẽ bị coi là thiếu
                result.MissingParameters.AddRange(ExtractPlaceholders(result.Subject).Union(ExtractPlaceholders(result.Body)).Distinct());
                return result;
            }

            // Extract all placeholders
            var subjectPlaceholders = ExtractPlaceholders(result.Subject);
            var bodyPlaceholders = ExtractPlaceholders(result.Body);
            var allContentPlaceholders = subjectPlaceholders.Union(bodyPlaceholders).Distinct().ToList();

            // Replace placeholders in Subject and Body
            foreach (var placeholder in allContentPlaceholders)
            {
                if (parameters.TryGetValue(placeholder, out var value))
                {
                    var replacement = value?.ToString() ?? string.Empty;
                    result.Subject = result.Subject.Replace($"{{{{{placeholder}}}}}", replacement);
                    result.Body = result.Body.Replace($"{{{{{placeholder}}}}}", replacement);
                }
                else
                {
                    result.MissingParameters.Add(placeholder);
                }
            }

            // Process email lists (To, Cc, Bcc)
            result.ToList = ProcessEmailList(result.ToList, parameters, result.MissingParameters);
            result.CcList = ProcessEmailList(result.CcList, parameters, result.MissingParameters);
            result.BccList = ProcessEmailList(result.BccList, parameters, result.MissingParameters);

            return result;
        }






        private string ProcessEmailList(string emailList, Dictionary<string, object> parameters, List<string> missingParameters)
        {
            if (string.IsNullOrEmpty(emailList))
                return emailList;

            var placeholders = ExtractPlaceholders(emailList);
            foreach (var placeholder in placeholders)
            {
                if (parameters.TryGetValue(placeholder, out var value))
                {
                    emailList = emailList.Replace($"{{{{{placeholder}}}}}", value?.ToString() ?? string.Empty);
                }
                else
                {
                    // Add to missing parameters if not already added from subject/body
                    if (!missingParameters.Contains(placeholder))
                    {
                        missingParameters.Add(placeholder);
                    }
                }
            }

            return emailList;
        }






        private List<string> ExtractPlaceholders(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new List<string>();

            var matches = PlaceholderRegex.Matches(text);
            return matches.Select(m => m.Groups[1].Value.Trim()).Distinct().ToList();
        }





        private EmailTemplateDto MapToDto(EmailTemplate template)
        {
            var dto = new EmailTemplateDto
            {
                Id = template.Id,
                Keyword = template.Keyword,
                Name = template.Name,
                Description = template.Description,
                Subject = template.Subject,
                ToList = template.ToList,
                CcList = template.CcList,
                BccList = template.BccList,
                MsgBody = template.MsgBody,
                IsHtml = template.IsHtml,
                Retry = template.Retry,
                IsActive = template.IsActive,
                CreatedDate = template.CreatedDate,
                ModifiedDate = template.ModifiedDate
            };

            if (!string.IsNullOrEmpty(template.AvailablePlaceholders))
            {
                try
                {
                    dto.AvailablePlaceholders = JsonSerializer.Deserialize<List<PlaceholderInfo>>(template.AvailablePlaceholders);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize AvailablePlaceholders for template {Id}. Setting to empty list.", template.Id);
                    dto.AvailablePlaceholders = new List<PlaceholderInfo>();
                }
            }
            else
            {
                dto.AvailablePlaceholders = new List<PlaceholderInfo>();
            }

            return dto;
        }

        #endregion





        private class ProcessedEmail
        {
            public string Subject { get; set; }
            public string Body { get; set; }
            public string ToList { get; set; }
            public string CcList { get; set; }
            public string BccList { get; set; }
            public List<string> MissingParameters { get; set; }
        }



    }
}
