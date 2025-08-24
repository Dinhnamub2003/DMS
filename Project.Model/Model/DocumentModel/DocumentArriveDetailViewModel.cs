using DocumentFormat.OpenXml.ExtendedProperties;
using Project.Data.Enum;
using Project.Model.Model.FileUploadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentArriveDetailViewModel
    {
        public int STT { get; set; }

        public int UserId { get; set; }

        public string? SymbolNumber { get; set; }

        // Ngày ban hành (từ DocumentTrackingBook)
        public DateTimeOffset? ArriveDate { get; set; }

        public bool? IsViewable { get; set; } = true;

        public bool? IsEditable { get; set; } = true;


        public bool? IsDeletable { get; set; } = true;

        public DocumentViewModel? DocumentDetail { get; set; }

        /// <summary>
        /// Lịch sử hoàn chỉnh của document (kết hợp từ DocumentShare và DocumentProcess)
        /// </summary>
        public List<DocumentHistoryModel>? DocumentHistory { get; set; }



    }
}
