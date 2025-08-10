using Project.Data.Enum;
using Project.Model.Model.FileUploadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentArriveViewModel
    {
        public int Id { get; set; }
        public string Summary { get; set; }
        public string ProcessingContent { get; set; }
        public UrgencyLevel Urgency { get; set; }
        public SecurityLevel Security { get; set; }
        public DocumentType Type { get; set; }

        public string ProcessingEndDate { get; set; }
        public string UserName { get; set; }


        public string SymbolNumber { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }


        public string DepartmentName { get; set; }

        public int DepartmentId { get; set; }
        public string OrganizationName { get; set; }
        public int OrganizationId { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public List<FileUploadViewModel> FileUploads { get; set; }
    }
}
