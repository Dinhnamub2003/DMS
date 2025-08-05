using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Service.Service.ComponentReferenceTemplate;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.CurrentNumberManager
{
    public class ComponentReferenceTemplateService(IUnitOfWork unitOfWork) : IComponentReferenceTemplateService
    {
        public async Task<Result<List<Data.Entity.ComponentReferenceTemplate>>> GetAllComponentReferenceTemplatesAsync()
        {
            try
            {
                var componentReferenceTemplates = await unitOfWork.ComponentReferenceTemplateRepository.GetQuery().ToListAsync();
                if (componentReferenceTemplates == null || !componentReferenceTemplates.Any())
                {
                    return Result<List<Data.Entity.ComponentReferenceTemplate>>.Failure("No component reference templates found.");
                }
                return Result<List<Data.Entity.ComponentReferenceTemplate>>.Success(componentReferenceTemplates);
            }
            catch(Exception ex)
            {
                return Result<List<Data.Entity.ComponentReferenceTemplate>>.Failure($"An error occurred while fetching component reference templates: {ex.Message} ");
            }
        }
    }
}
