using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class FixHtmlRequest
    {
        public string CurrentHtmlContent { get; set; }
        public string CurrentSubject { get; set; }
        public List<HtmlValidationError> ValidationErrors { get; set; } = new();
        public List<string> RequiredPlaceholders { get; set; } = new();
    }
}
