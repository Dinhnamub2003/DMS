using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentShareAddModel
    {
        public int DocumentId { get; set; }

        public SharePurpose Purpose { get; set; }

        public bool IsViewable { get; set; } = true;

        public bool IsEditable { get; set; } = false;

        public bool IsDeletable { get; set; } = false;

        public List<int> UserIds { get; set; } = new List<int>();
        public string Request { get; set; }
        public int CreatedBy { get; set; }
    }
}
