using System;
using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.UserModel
{
    public class AdminCreateModel
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        // Optional: if provided, create with password; otherwise set HasPassword=false
        [StringLength(100, MinimumLength = 6)]
        public string? Password { get; set; }

        public DateTime? Dob { get; set; }

        public bool Gender { get; set; } = true;

        [Required]
        public int OrganizationId { get; set; }

        public int? DeptId { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
// test sonarqube