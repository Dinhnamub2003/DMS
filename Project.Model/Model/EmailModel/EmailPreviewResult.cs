using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class EmailPreviewResult
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public string ToList { get; set; }
        public string CcList { get; set; }
        public string BccList { get; set; }
        public List<string> MissingParameters { get; set; }
    }
}
