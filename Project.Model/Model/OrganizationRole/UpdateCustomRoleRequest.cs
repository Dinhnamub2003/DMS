using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationRole
{
    public class UpdateCustomRoleRequest
    {
        [StringLength(500)]
        public string DisplayName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
