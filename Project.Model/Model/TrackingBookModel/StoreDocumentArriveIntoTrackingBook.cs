using Project.Model.Model.DocumentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.TrackingBookModel
{
    public class StoreDocumentArriveIntoTrackingBook
    {


        public string? ValueReferenceNumber { get; set; }
        public string? SymbolNumber { get; set; }
        public int TrackingBookId { get; set; }
        public int DocumentId { get; set; }
        public string? Signer { get; set; }
        public int? NumberPage { get; set; }
        public DateTimeOffset PublishDate { get; set; }
        public string? OrganizationSenderName { get; set; }
        public DocumentTransferAddModel? model { get; set; }
    }
}
