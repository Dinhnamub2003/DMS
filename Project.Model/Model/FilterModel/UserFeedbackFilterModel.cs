using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.FilterModel
{
    public class UserFeedbackFilterModel
    {
        public string? Keyword { get; set; }

        public int? Department { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
}
