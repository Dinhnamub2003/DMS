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
        public async Task<Result<List<Organization>>> GetOrganizationByUser(int userId, string? keyword = null)
        {
            try
            {
                var organization = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Organization)
                    .ToListAsync();
                if (organization == null)
                {
                    return Result<List<Organization>>.Failure("Không tim thấy đơn vị nào.");
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {   
                    organization = [.. organization.Where(o => o.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))];
                }
                return Result<List<Organization>>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<List<Organization>>.Failure($"Lỗi: {ex.Message}");
            }
        }
    }
}
