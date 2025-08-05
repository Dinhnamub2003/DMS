using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.EmailModel;

namespace Project.Service.Service.Email.TemplateService
{
    public interface IGeminiEmailTemplateService
    {
        Task<GeneratedTemplateResult> GenerateEmailTemplateAsync(GenerateTemplateRequest request);
        Task<GeneratedTemplateResult> RefineTemplateAsync(RefineTemplateRequest request);
        Task<HtmlValidationResult> ValidateHtmlTemplateAsync(ValidateHtmlRequest request);
        Task<GeneratedTemplateResult> FixHtmlTemplateAsync(FixHtmlRequest request);
    }
}
