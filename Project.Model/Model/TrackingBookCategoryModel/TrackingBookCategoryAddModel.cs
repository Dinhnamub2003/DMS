using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.TrackingBookCategoryModel
{
    public class TrackingBookCategoryAddModel
    {
        public int[] CategoryIds { get; set; }
        public int TrackingBookId { get; set; }
        public int CurrentNumber { get; set; }
    }
}
