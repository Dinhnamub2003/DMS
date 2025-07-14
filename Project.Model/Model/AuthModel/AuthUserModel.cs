using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.AuthModel
{
    // Project.Model/Model/AuthModel/AuthUserModel.cs
    public class AuthUserModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Avatar { get; set; }

        // 🔥 THÊM PERMISSIONS TỪ AUTH API
        public List<string> Permissions { get; set; } = new List<string>();
        public string RoleName { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
    }

}
