using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.FollowerModel;
using Project.Model.Model.TrackingBookCategoryModel;

namespace Project.Model.Model.TrackingBookModel
{
    public class TrackingBookViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string StartNumber { get; set; }
        public string DisplayOrderNumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool ResetBook { get; set; }
        public int? OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public List<AdministratorViewModel> Administrators { get; set; }
        public List<FollowerViewModel> Followers { get; set; }
        public List<TrackingBookCategoryViewModel> TrackingBookCategories { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeleteAt { get; set; }
        public string? TemplateReference { get; set; }
    }
}