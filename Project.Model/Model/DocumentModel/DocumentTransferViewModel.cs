using Project.Data.Entity;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferViewModel
    {
        public int DoucmentId { get; set; } 
        public int OrganizationId { get; set; }
        public List<int> UserIds { get; set; } = new List<int>();
        public DocumentTransferStatus Status { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public string? Signer { get; set; }
        public string? ValueReferenceNumber { get; set; }

        public Document Document { get; set; } = new Document();
    }
}
