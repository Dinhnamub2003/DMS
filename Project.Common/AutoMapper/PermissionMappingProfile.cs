using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Project.Data.Entity;
using Project.Model.Model.UserModel.PermissionModel;

namespace Project.Common.AutoMapper
{
    public class PermissionMappingProfile : Profile
    {
        public PermissionMappingProfile()
        {
            CreateMap<Permission, PermissionViewModel>();
        }
    }

}
