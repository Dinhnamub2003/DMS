using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.EmailModel;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel; // Import ResponseModel

namespace Project.Service.Service.Email.TemplateService
{
    public interface IEmailTemplateService
    {
        // Template Management
        Task<ResponseModel<EmailTemplateDto>> CreateTemplateAsync(CreateEmailTemplateDto dto);
        Task<ResponseModel<EmailTemplateDto>> UpdateTemplateAsync(UpdateEmailTemplateDto dto);
        Task<ResponseModel> DeleteTemplateAsync(int id); // Changed from Task<bool>
        Task<ResponseModel<EmailTemplateDto>> GetTemplateByIdAsync(int id); // Changed from Task<EmailTemplateDto>
        Task<ResponseModel<EmailTemplateDto>> GetTemplateByKeywordAsync(string keyword); // Changed from Task<EmailTemplateDto>
        Task<ResponseModel<List<EmailTemplateDto>>> GetAllTemplatesAsync(bool includeInactive = false); // Changed from Task<List<EmailTemplateDto>>



        // Email Operations
        Task<ResponseModel<int>> SendEmailAsync(EmailRequestDto request); // Changed from Task<int>
        Task<ResponseModel<List<int>>> SendBulkEmailAsync(List<EmailRequestDto> requests); // Changed from Task<List<int>>
        Task<ResponseModel<EmailPreviewResult>> PreviewEmailAsync(PreviewEmailDto preview); // Changed from Task<EmailPreviewResult>

        // Placeholder Operations
        Task<ResponseModel<List<PlaceholderInfo>>> GetAvailablePlaceholdersForTemplateAsync(string keyword); // Changed from Task<List<PlaceholderInfo>>
        Task<ResponseModel<bool>> ValidatePlaceholdersAsync(string templateKeyword, Dictionary<string, object> parameters); // Changed from Task<bool>
    }
}
