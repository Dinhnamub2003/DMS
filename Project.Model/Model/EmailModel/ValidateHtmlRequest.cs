using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class ValidateHtmlRequest
    {
        public string HtmlContent { get; set; }
        public string Subject { get; set; }
        public List<string> ExpectedPlaceholders { get; set; } = new();
    }
}
