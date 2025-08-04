using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{


    public class AppUser : IdentityUser<int>, IAuditTable, ISoftDelete
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        [Required]
        [StringLength(255)]
        public override string Email { get; set; }
        [StringLength(255)]
        public string Avatar { get; set; }
        public DateTime? Dob { get; set; }
        public bool Gender { get; set; }
        public int Status { get; set; }
        // Foreign Keys - Direct Role relationship (NO UserRole table)
        public int? OrganizationId { get; set; }
        public int? DeptId { get; set; }
        public int? RoleId { get; set; } // Direct role reference
        // Navigation Properties
        [ForeignKey("OrganizationId")]
        public virtual Organization Organization { get; set; }
        [ForeignKey("DeptId")]
        public virtual Department Department { get; set; }
        [ForeignKey("RoleId")]
        public virtual AppRole Role { get; set; } // Direct role relationship
        // Identity relationships (minimal, no UserRole)
        public virtual ICollection<IdentityUserClaim<int>> Claims { get; set; }
        public virtual ICollection<IdentityUserLogin<int>> Logins { get; set; }
        public virtual ICollection<IdentityUserToken<int>> Tokens { get; set; }
        // Custom relationships
        public virtual ICollection<UserPermission> UserPermissions { get; set; } = new
List<UserPermission>();
        public virtual ICollection<DocumentProcess> DocumentProcesses { get; set; } = new
List<DocumentProcess>();
        public virtual ICollection<DocumentFeedback> DocumentFeedbacks { get; set; } = new
List<DocumentFeedback>();
        public virtual ICollection<DocumentShared> DocumentShared { get; set; } = new
List<DocumentShared>();

        // Custom relationships
        public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public virtual ICollection<DocumentStatus> DocumentStatuses { get; set; } = new List<DocumentStatus>();
        public virtual ICollection<FileUpload> FileUploads { get; set; } = new List<FileUpload>();
        public virtual ICollection<UserPermission> ProvidedPermissions { get; set; } = new List<UserPermission>();
        public virtual ICollection<Administrator> Administrators { get; set; } = new List<Administrator>();
        public virtual ICollection<Follower> Followers { get; set; } = new List<Follower>();
        public virtual ICollection<UserPermission> ProvidedPermissions { get; set; } = new
List<UserPermission>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        // NEW: Navigation properties for OrganizationInvitation


        public virtual ICollection<InvitationToken> SentInvitationTokens { get; set; } = new List<InvitationToken>(); // Các token mời mà người dùng này đã gửi
        public virtual ICollection<InvitationToken> UsedInvitationTokens { get; set; } = new List<InvitationToken>(); // Các token mời mà người dùng này đã sử dụng
        public virtual ICollection<OrganizationInvitation> SentInvitations { get; set; } = new
List<OrganizationInvitation>(); // Các lời mời người dùng này đã gửi
        public virtual ICollection<OrganizationInvitation> HandledInvitations { get; set; } = new
List<OrganizationInvitation>(); // Các lời mời người dùng này đã xử lý (chấp nhận/từ chối)
        // IAuditTable implementation
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        // ISoftDelete implementation
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }
        public void Undo()
        {
            IsDeleted = false;

            DeleteAt = null;
        }
        // Computed Properties
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
        [NotMapped]
        public string DisplayName => !string.IsNullOrEmpty(FullName) ? FullName : UserName ?? Email;
        [NotMapped]
        public bool HasPassword => !string.IsNullOrEmpty(PasswordHash);
        // Helper methods for role management
        [NotMapped]
        public string RoleName => Role?.Name;
        [NotMapped]
        public string RoleDisplayName => Role?.DisplayName ?? Role?.Name;
    }

}
