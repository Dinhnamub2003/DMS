using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentShareViewModel
    {
        public int DocumentId { get; set; }


        public DocumentShareStatus? Status { get; set; }

        public SharePurpose? Purpose { get; set; }

        public bool IsViewable { get; set; } 

        public bool IsEditable { get; set; } 
       

        public bool IsDeletable { get; set; } 

        public string? CreatedDate { get; set; }
       
        public DocumentGoViewModel? DocumentDetail { get; set; }

        /// <summary>
        /// Lịch sử hoàn chỉnh của document (kết hợp từ DocumentShare và DocumentProcess)
        /// </summary>
        public List<DocumentHistoryModel>? DocumentHistory { get; set; }

    }
}
