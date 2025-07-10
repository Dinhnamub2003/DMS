using Project.Data.Entity;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.FileUploadModel;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentGoViewModel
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

    }
}
