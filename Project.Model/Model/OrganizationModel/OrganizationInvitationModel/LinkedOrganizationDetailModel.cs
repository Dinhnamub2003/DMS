using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{


    public class LinkedOrganizationDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<DepartmentDetailModel> Departments { get; set; }
    }

    public class DepartmentDetailModel
    {
        public int Id { get; set; } // Giả định ID phòng ban là int
        public string Name { get; set; }
        public List<UserDetailModel> Users { get; set; }
    }

    public class UserDetailModel
    {
        public int Id { get; set; } // Giả định ID người dùng là int
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Position { get; set; }
    }

    public class SimpleOrganizationViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

}
