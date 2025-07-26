using Project.Data.Enum;
using Project.Model.Model.ReferenceTemplateModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.TrackingBookModel
{
    public class TrackingBookUpdateModel
    {
        public string Name { get; set; }
        public TrackingBookStatus Status { get; set; }
        public TrackingBookType Type { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool ResetBook { get; set; }
        public int[] Administrators { get; set; }
        public int[] Followers { get; set; }
        public int[] TrackingBookCategories { get; set; }
    }
}
