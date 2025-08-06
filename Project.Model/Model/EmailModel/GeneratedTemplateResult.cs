using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class GeneratedTemplateResult
    {
        public bool IsSuccess { get; set; }
        public string Subject { get; set; }
        public string HtmlBody { get; set; }
        public string TextBody { get; set; }
        public List<PlaceholderInfo> SuggestedPlaceholders { get; set; } = new();
        public string DesignNotes { get; set; }
        public string ErrorMessage { get; set; }
        public List<FixedError> FixedErrors { get; set; } = new(); // Thêm mới
    }


}
