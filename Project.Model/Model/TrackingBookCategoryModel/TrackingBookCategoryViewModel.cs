using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.TrackingBookCategoryModel
{
    public class TrackingBookCategoryViewModel
    {
        public int Id { get; set; }
        public int CurrentNumber { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TrackingBookId { get; set; }
        public string TrackingBookName { get; set; }
    }
}
