using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookAddModel
    {
        public int DocumentId { get; set; }
        public int TrackingBookId { get; set; }
        public string? ValueRefernceNumber { get; set; }
        public int RefernceTemplateId { get; set; }
        public int CreatedBy { get; set; }
        public int? NumberPage { get; set; }
    }
}
