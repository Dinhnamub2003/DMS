using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class GenerateTemplateRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Subject { get; set; }
        public List<PlaceholderInfo> Placeholders { get; set; } = new();
        public string UserInstructions { get; set; } // Yêu cầu đặc biệt từ user
        public string TemplateType { get; set; } // welcome, notification, invoice, etc.
        public string BrandColors { get; set; } // Màu sắc thương hiệu
        public string CompanyName { get; set; }
    }

}
