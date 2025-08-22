using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookViewDetailModel
    {
        public int Id { get; set; }
        public int DocumentId { get; set; }
        public int TrackingBookId { get; set; }
        public int NumberPage { get; set; }
        public string Signer { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
    }
}