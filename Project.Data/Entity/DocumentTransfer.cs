using Project.Data.Abstractions.Entities;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class DocumentTransfer : EntityAuditBase<int>
    {
        public int OrganizationId { get; set; }
        public string? DepartmentIds { get; set; }
        public int DocumentId { get; set; }
        public DocumentTransferStatus Status { get; set; }
        public string? UserIds { get; set; }
        public int OrganizationSenderId { get; set; }
        public string? SymbolNumber { get; set; }
        public string? Signer { get; set; }
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
