using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class EmailTemplateDto
    {
        public int Id { get; set; }
        public string Keyword { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Subject { get; set; }
        public string ToList { get; set; }
        public string CcList { get; set; }
        public string BccList { get; set; }
        public string MsgBody { get; set; }
        public bool IsHtml { get; set; }
        public bool Retry { get; set; }
        public bool IsActive { get; set; }
        public List<PlaceholderInfo> AvailablePlaceholders { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
