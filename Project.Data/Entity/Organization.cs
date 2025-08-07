using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class Organization : EntityAuditBase<int>
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public int Status { get; set; }
        // Navigation Properties
        public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
        public virtual ICollection<AppUser> Users { get; set; } = new List<AppUser>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        // NEW: Navigation properties for OrganizationInvitation
        public virtual ICollection<OrganizationInvitation> SentInvitations { get; set; } = new
List<OrganizationInvitation>(); // Các lời mời đã gửi
        public virtual ICollection<OrganizationInvitation> ReceivedInvitations { get; set; } = new
List<OrganizationInvitation>(); // Các lời mời đã nhận
        // NEW: Navigation properties for OrganizationLink
        // Một tổ chức có thể là Organization1 hoặc Organization2 trong một liên kết
        public virtual ICollection<OrganizationLink> LinksAsOrganization1 { get; set; } = new
List<OrganizationLink>();
        public virtual ICollection<OrganizationLink> LinksAsOrganization2 { get; set; } = new
List<OrganizationLink>();
        public virtual ICollection<TrackingBook> TrackingBooks { get; set; } = new List<TrackingBook>();

        // NEW: Thêm Collection cho AppRole
        public virtual ICollection<AppRole> Roles { get; set; } = new List<AppRole>();

        //// THÊM VÀO ĐÂY: Collection cho OrganizationRole
        //public virtual ICollection<OrganizationRole> OrganizationRoles { get; set; } = new List<OrganizationRole>();
    }
}
