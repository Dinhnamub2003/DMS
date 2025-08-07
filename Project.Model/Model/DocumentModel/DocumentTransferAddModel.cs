using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferAddModel
    {
        public int DocumentId { get; set; }
        public int OrganizationId { get; set; }
        public string UserIds { get; set; }
    }
}
