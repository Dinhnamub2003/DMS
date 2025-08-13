using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DepartmentModel
{
    public class DepartmentCreateModel
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int OrganizationId { get; set; } // Cần OrganizationId khi tạo phòng ban
    }
}
