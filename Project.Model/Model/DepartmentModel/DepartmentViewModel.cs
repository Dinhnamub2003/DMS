using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DepartmentModel
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        
        // Audit info
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public string CreatedByName { get; set; }
        public string ModifiedByName { get; set; }
        
        // Statistical info
        public int UserCount { get; set; } // Số lượng nhân viên trong phòng ban
        public int CategoryCount { get; set; } // Số lượng category thuộc phòng ban
        public int DocumentCount { get; set; } // Số lượng document thuộc phòng ban
        
        // Soft delete info
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }
    }
}
