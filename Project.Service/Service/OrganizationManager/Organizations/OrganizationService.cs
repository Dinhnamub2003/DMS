using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Project.Service.Service.OrganizationManager.Organizations
{
    public class OrganizationService(IUnitOfWork unitOfWork) : IOrganizationService
    {
        public async Task<Result<Organization>> GetCurrentOrganizationIdByUser(int userId)
        {
            try
            {
                var organization = await unitOfWork.AppUserRepository.GetQuery()
                   .Where(u => u.Id == userId)
                   .Select(u => u.Organization)
                   .FirstOrDefaultAsync();
                if (organization == null)
                {
                    return Result<Organization>.Failure("Organization not found.");
                }
               
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<Organization>.Failure($"Error: {ex.Message}");
            }
        }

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
                    return Result<List<Organization>>.Failure("Organization not found.");
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    organization = [.. organization.Where(o => o.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))];
                }
                return Result<List<Organization>>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<List<Organization>>.Failure($"Error: {ex.Message}");
            }
        }
        public async Task<Result<int>> GetOrganizationIdByUser(int userId)
        {
            try
            {
                var organizationId = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.OrganizationId)
                    .FirstOrDefaultAsync();

                if (organizationId <= 0)
                {
                    return Result<int>.Failure("Organization not found");
                }

                return Result<int>.Success((int)organizationId);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
