using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;
namespace Project.Service.Service.ComponentReferenceTemplate
{
    public interface IComponentReferenceTemplateService
    {
        Task<Result<List<Project.Data.Entity.ComponentReferenceTemplate>>> GetAllComponentReferenceTemplatesAsync();
    }
}
