using System;

namespace Project.Model.Model.CommonModel
{
    public class ReceiverInfoDto
    {
        public string Type { get; set; } // "organization" | "department" | "user"
        public int? OrganizationId { get; set; }
        public string? OrganizationNames { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentNames { get; set; }
        public int? UserId { get; set; }
        public string? UserNames { get; set; }
    }
}
