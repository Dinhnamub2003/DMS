using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Project.Model.Model.CommonModel;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookUpdateModel
    {
        public int DocumentId { get; set; }

        public DateTime PublishDate { get; set; }
        public List<ReceiverInfoDto> Receivers { get; set; } = new List<ReceiverInfoDto>();
    }
}