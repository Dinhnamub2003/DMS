using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.AuthModel
{
    public class UserData
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string DisplayName { get; set; }
        public string Avatar { get; set; }
        public DateTime? Dob { get; set; }
        public bool Gender { get; set; }
        public int Status { get; set; }
        public string PhoneNumber { get; set; }
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public int DeptId { get; set; }
        public string DepartmentName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }
        public string RoleDescription { get; set; }
        public List<string> RolePermissions { get; set; } = new List<string>();
        public List<string> UserPermissions { get; set; } = new List<string>();
        public List<string> AllPermissions { get; set; } = new List<string>();
    }
}
