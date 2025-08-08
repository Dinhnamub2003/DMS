using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class EmailRequestDto
    {
        public string TemplateKeyword { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public string OverrideToList { get; set; }
        public string OverrideCcList { get; set; }
        public string OverrideBccList { get; set; }
        public DateTime? ScheduledTime { get; set; }

        // Bổ sung thuộc tính này
        public List<AttachmentInfo> Attachments { get; set; }
    }
}
