using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class HtmlValidationResult
    {
        public bool IsValid { get; set; }
        public List<HtmlValidationError> Errors { get; set; } = new();
        public List<HtmlValidationWarning> Warnings { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
    }

}
