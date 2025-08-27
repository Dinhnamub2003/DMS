using Project.Model.Model.DocumentTrackingBookModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferDetailViewModel
    {
       

            public string? ValueReferenceNumber { get; set; }
            public string? SymbolNumber { get; set; }
            public string? TrackingBookName { get; set; }

            public int DocumentId { get; set; }
            public string? Signer { get; set; }
            public int? NumberPage { get; set; }

            // Thông tin user tạo công văn
            public int? CreatedBy { get; set; }
            public DateTimeOffset? PublishDate { get; set; }
            public string? OrganizationSenderName { get; set; }
            // Nhóm người nhận theo đơn vị/phòng ban/người dùng đích danh
            public List<ReceiverGroupViewModel>? ReceiverGroups { get; set; }

        }
    
}
