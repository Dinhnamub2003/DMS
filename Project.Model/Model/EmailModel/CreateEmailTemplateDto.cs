using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class CreateEmailTemplateDto
    {
        [Required]
        [StringLength(100)]
        public string Keyword { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(255)]
        public string Subject { get; set; }

        public string ToList { get; set; }
        public string CcList { get; set; }
        public string BccList { get; set; }

        [Required]
        public string MsgBody { get; set; }

        public bool IsHtml { get; set; } = true;
        public bool Retry { get; set; } = false;
        public List<PlaceholderInfo> AvailablePlaceholders { get; set; }
    }
}
