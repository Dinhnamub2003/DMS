using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class PreviewEmailDto
    {
        public int TemplateId { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }

}
