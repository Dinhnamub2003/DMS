using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Abstractions.Entities
{
    public interface ISoftDelete
    {
        public bool IsDeleted { get; set; }

        public DateTimeOffset? DeleteAt { get; set; }
        public void Undo()
        {
            IsDeleted = false;
            DeleteAt = null;
        }
    }
}
