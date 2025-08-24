using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookDetailViewModel
    {
   
        public string? ValueReferenceNumber { get; set; }
        
     
        public int DocumentId { get; set; }
        public string? TrackingBookName { get; set; }
        public string? Signer { get; set; }
        public int? NumberPage { get; set; }
        
        // Thông tin user tạo công văn
        public int CreatedBy { get; set; }

    }
}