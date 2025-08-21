using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookUpdateModel
    {
        public int DocumentId { get; set; }

        public DateTime PublishDate { get; set; }
        public List<ReceiverInfoModel> Receivers { get; set; } = new List<ReceiverInfoModel>();
    }

    public class ReceiverInfoModel
    {
        public string Type { get; set; } // "organization" | "department" | "user"
        public List<int>? OrganizationIds { get; set; }
        public List<string>? OrganizationNames { get; set; }
        public List<int>? DepartmentIds { get; set; }
        public List<string>? DepartmentNames { get; set; }
        public List<int>? UserIds { get; set; }
        public List<string>? UserNames { get; set; }
    }
}