using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Abstractions.Entities
{
    public abstract class EntityAuditBase<TKey> : EntityBase<TKey>, IAuditTable, ISoftDelete
    {
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }

        public virtual void Undo()
        {
            IsDeleted = false;
            DeleteAt = null;
        }
    }

}
