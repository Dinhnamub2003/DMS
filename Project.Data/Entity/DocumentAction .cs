using Project.Data.Abstractions.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class DocumentAction : EntityAuditBase<int>
    {

        public string Code { get; set; }

        public string? Description { get; set; }
    }

}
