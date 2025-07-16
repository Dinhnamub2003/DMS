using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.OrganizationManager
{
    public class OrganizationService(IUnitOfWork unitOfWork) : IOrganizationService
    {
        public async Task<Result<Organization>> GetOrganizationByUser(int userId)
        {
            try
            {
                var organization = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Organization)
                    .FirstOrDefaultAsync();
                if (organization == null)
                {
                    return Result<Organization>.Failure("Không tim thấy đơn vị nào.");
                }
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<Organization>.Failure($"Lỗi: {ex.Message}");
            }
        }
    }
}
