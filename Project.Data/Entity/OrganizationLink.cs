using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class OrganizationLink : EntityAuditBase<int> // Kế thừa EntityAuditBase để có IAuditTable và ISoftDelete
    {
        [Required]
        public int Organization1Id { get; set; } // ID của tổ chức thứ nhất trong liên kết
        [Required]
        public int Organization2Id { get; set; } // ID của tổ chức thứ hai trong liên kết
        public DateTimeOffset LinkDate { get; set; } = DateTimeOffset.UtcNow; // Thời gian liên kết 
                                                                              // được thiết lập
        public LinkStatus Status { get; set; } // Trạng thái của liên kết 
                                               //  (Active, Inactive, Terminated)
        public DateTimeOffset? TerminatedDate { get; set; } // Thời gian liên kết bị chấm dứt (null 

        // Navigation Properties
        [ForeignKey("Organization1Id")]
        public virtual Organization Organization1 { get; set; }
        [ForeignKey("Organization2Id")]
        public virtual Organization Organization2 { get; set; }
    }
}
