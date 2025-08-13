using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DepartmentModel
{
    public class DepartmentUpdateModel
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        // OrganizationId thường không được cập nhật trực tiếp qua đây,
        // nếu có nhu cầu thì thêm vào.
    }
}
