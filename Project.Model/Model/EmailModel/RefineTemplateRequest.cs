using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class RefineTemplateRequest
    {
        public string CurrentSubject { get; set; }
        public string CurrentHtmlBody { get; set; }
        public List<PlaceholderInfo> ExistingPlaceholders { get; set; } = new();
        public string RefinementInstructions { get; set; } // Yêu cầu cải thiện
    }
}
