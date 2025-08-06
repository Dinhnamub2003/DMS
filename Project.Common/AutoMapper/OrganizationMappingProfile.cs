using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Project.Data.Entity;
using Project.Model.Model.OrganizationModel.Organization;

namespace Project.Common.AutoMapper
{
    public class OrganizationMappingProfile : Profile
    {
        public OrganizationMappingProfile()
        {
            // Ánh xạ từ Entity sang ViewModel
            CreateMap<Organization, OrganizationViewModel>();

            // Ánh xạ từ CreateModel sang Entity
            CreateMap<OrganizationCreateModel, Organization>();

            // Ánh xạ từ UpdateModel sang Entity (sẽ cập nhật các trường tương ứng)
            CreateMap<OrganizationUpdateModel, Organization>();
        }
    }
}
