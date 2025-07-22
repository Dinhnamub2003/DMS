using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class AppRefreshToken : IAuditTable, ISoftDelete
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; } // Foreign key to AppUser
        public virtual AppUser User { get; set; } // Navigation property

        [Required]
        [StringLength(500)] // Adjust length as needed for your token format
        public string Token { get; set; }

        // If you want to store the Jti from the JWT Access Token for revocation purposes
        [StringLength(256)]
        public string JwtId { get; set; }

        public DateTimeOffset Expires { get; set; } // When the refresh token expires
        public DateTimeOffset Created { get; set; } // When the refresh token was created

        public DateTimeOffset? Revoked { get; set; } // When the refresh token was revoked

        [StringLength(500)]
        public string? ReplacedByToken { get; set; } // If using Refresh Token Rotation, store the new token that replaced this one

        [StringLength(250)]
        public string? ReasonRevoked { get; set; } // Reason for revocation (e.g., "Logged out", "Compromised")

        [NotMapped]
        public bool IsExpired => DateTimeOffset.UtcNow >= Expires;

        [NotMapped]
        public bool IsRevoked => Revoked != null;

        [NotMapped]
        public bool IsActive => !IsRevoked && !IsExpired;

        // IAuditTable implementation
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }

        // ISoftDelete implementation (though less common for refresh tokens, good for consistency)
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }

        public void Undo()
        {
            IsDeleted = false;
            DeleteAt = null;
        }
    }
}
