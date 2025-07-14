using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }
        public DateTime? Dob { get; set; }
        public bool Gender { get; set; }
        public int Status { get; set; }

        // Organization & Department info
        public int? OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public int? DeptId { get; set; }
        public string DepartmentName { get; set; }

        // Role info
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }

        // Computed properties
        public string FullName { get; set; }
        public string DisplayName { get; set; }
        public bool HasPassword { get; set; }

        // Audit info (có thể hiển thị cho admin)
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        // Soft delete info
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }
    }

}
