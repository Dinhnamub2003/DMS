using Project.Data.Abstractions.Entities;
using Project.Data.Constants;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class DocumentHistory : EntityAuditBase<int>
    {
        public int ActionId { get; set; }

        public int DocumentId { get; set; }

        public string? CreatedByName { get; set; }

        public List<string> ToSomebody { get; set; }


        [ForeignKey("ActionId")]
        public virtual DocumentAction? DocumentAction { get; set; }

        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
    }
}
