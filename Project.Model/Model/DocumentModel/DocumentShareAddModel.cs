using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentShareAddModel 
    {
        public int? DocumentId { get; set; }

        public long? WorkflowId { get; set; }

        public string? Condition { get; set; }

        public List<ResultAddShareModel> Model { get; set; } = new List<ResultAddShareModel>();
        public string? Request { get; set; }

        //public int WorkFlowId { get; set; }
    }
}
