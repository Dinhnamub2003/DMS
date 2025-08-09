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
        public string Summary { get; set; }
        public string ProcessingContent { get; set; }
        public string Urgency { get; set; }
        public string Security { get; set; }
        public string Type { get; set; }

        public string ProcessingEndDate { get; set; }
        public string UserName { get; set; }

        public string Location { get; set; }

        public string SymbolNumber { get; set; }


        public string CategoryName { get; set; }


        public string DepartmentName { get; set; }


        public string OrganizationName { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public List<FileUploadViewModel> FileUploads { get; set; }
    }
}
