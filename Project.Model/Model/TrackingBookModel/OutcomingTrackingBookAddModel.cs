using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Enum;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.FollowerModel;
using Project.Model.Model.ReferenceTemplateModel;

namespace Project.Model.Model.TrackingBookModel
{
    public class OutcomingTrackingBookAddModel
    {
        public string Name { get; set; }
        public TrackingBookStatus Status { get; set; }
        public TrackingBookType Type { get; set; }
        public int StartNumber { get; set; }
        public int? DisplayOrderNumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool ResetBook { get; set; }
        public int? OrganizationId { get; set; }
        public int[] Administrators { get; set; }
        public int[] Followers { get; set; }
        public int[] TrackingBookCategories { get; set; }
        public ReferenceTemplateUpdateModel ReferenceTemplate { get; set; }
    }
}