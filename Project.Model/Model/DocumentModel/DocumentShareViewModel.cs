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
        public string? Request { get; set; }
        public string ?CreatedDate { get; set; }
        public string? ModifiedDate { get; set; }
        public DocumentGoViewModel? DocumentDetail { get; set; }


        //public List<DocumentFeedbackViewModel>? DocumentFeedbackView { get; set; }
        public string? SharedByUserName { get; set; } 
        public List<DocumentShareDetailModel>? DocumentShareDetail { get; set; } 

    }
}
