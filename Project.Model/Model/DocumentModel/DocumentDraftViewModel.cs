using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentDraftViewModel
    {
        public string Status { get; set; }

        
        public string Summary { get; set; }

        public string CreatedDate { get; set; }
        public string Type { get; set; }
        public string Ugency { get; set; }  
        public string CategoryName { get; set; }
        public string DepartmentName { get; set; }
        public string OrganizationName { get; set; }
        public string ProcessingEndDate { get; set; }
    }
}
