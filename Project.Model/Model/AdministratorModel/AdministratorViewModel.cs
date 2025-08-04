using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.AdministratorModel
{
    public class AdministratorViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }
        public int? OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public int? DeptId { get; set; }
        public string DepartmentName { get; set; }
        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }
        public string FullName { get; set; }
        public string DisplayName { get; set; }
    }
}
