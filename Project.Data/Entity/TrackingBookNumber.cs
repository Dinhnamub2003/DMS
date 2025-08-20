using Project.Data.Abstractions.Entities;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class TrackingBookNumber  : EntityAuditBase<int>
    {
        public int TrackingBookId { get; set; }
        public DateTime ExpriedDate { get; set; }
        public NumberStatus? Status { get; set; }

        public int Number { get; set; }


        public int UserId { get; set; }

        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }
    }
}
