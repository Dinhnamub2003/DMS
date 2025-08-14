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
        public int[] Administrators { get; set; }
        public int[] Followers { get; set; }
    }
}
