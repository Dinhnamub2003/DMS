using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.UserModel.PermissionModel;

namespace Project.Model.Model.OrganizationRole
{
    public class CustomRoleViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public bool IsCustom { get; set; }
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public int UserCount { get; set; }
        public int PermissionCount { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string CreatedByName { get; set; }
        public List<PermissionViewModel> Permissions { get; set; } = new List<PermissionViewModel>();
    }
}
