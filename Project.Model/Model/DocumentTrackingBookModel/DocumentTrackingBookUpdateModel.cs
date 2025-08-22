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
        public int? OrganizationId { get; set; }
        public string? OrganizationNames { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentNames { get; set; }
        public int? UserId { get; set; }
        public string? UserNames { get; set; }
    }
}