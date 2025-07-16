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

        public string CreatedUserName { get; set; }

        public string Status { get; set; }

        public string Purpose { get; set; }

        public bool IsViewable { get; set; } = true;

        public bool IsEditable { get; set; } = false;

        public bool IsDeletable { get; set; } = false;
        public string ProcessStatus { get; set; }
        public string Request { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public List<FileUploadViewModel> MainFiles { get; set; } // File chính
        public List<FileUploadViewModel> RelatedFiles { get; set; } // File đính kèm
        public List<string> SharedToUserNames { get; set; } = new(); // Danh sách người được chia sẻ

    }
}
