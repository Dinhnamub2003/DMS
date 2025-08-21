using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferAddModel
    {
        public int DocumentId { get; set; }
        public int OrganizationSenderId { get; set; }
        public List<int>? OrganizationIds { get; set; }
        public List<DepartmentModel>? Departments { get; set; }
        public List<UserModel>? Users { get; set; }
    }

    public class DepartmentModel
    {
        public int DepartmentId { get; set; }   
        public int OrganizationId { get; set; }
    }
    public class UserModel
    {
        public int UserId { get; set; }
        public int OrganizationId { get; set; }
    }
}
