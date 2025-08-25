using System;
using System.Collections.Generic;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class ReceiverGroupViewModel
    {
        public int? OrganizationId { get; set; }
        public string? OrganizationNames { get; set; }
        public List<DepartmentGroupViewModel> Departments { get; set; } = new List<DepartmentGroupViewModel>();
        public List<UserReceiverViewModel> Users { get; set; } = new List<UserReceiverViewModel>();
    }

    public class DepartmentGroupViewModel
    {
        public int? OrganizationId { get; set; }
        public string? OrganizationNames { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentNames { get; set; }
        public List<UserReceiverViewModel> Users { get; set; } = new List<UserReceiverViewModel>();
    }

    public class UserReceiverViewModel
    {
        public int UserId { get; set; }
        public string? UserNames { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentNames { get; set; }
        public int? OrganizationId { get; set; }
        public string? OrganizationNames { get; set; }
    }
}


