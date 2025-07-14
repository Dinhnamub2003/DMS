using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentFeedbackAddModel
    {
        public string Content { get; set; }
        public int UserId { get; set; }
        public int DocumentId { get; set; }
    }
}
