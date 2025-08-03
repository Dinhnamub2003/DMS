using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class ResultAddShareModel
    {
        public bool IsViewable { get; set; } = false;

        public bool IsEditable { get; set; } = false;

        public bool IsDeletable { get; set; } = false;
        public int UserId { get; set; }
    }
}
