using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Service.Service.OrganizationManager;
using Project.Service.Service.OrganizationManager.Organizations;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DepartmentManager
{
    public class DepartmentService(IUnitOfWork unitOfWork, IMapper mapper, IOrganizationService organizationService) : IDepartmentService
    {
        public async Task<Result<List<Department>>> GetAllDepartmentsAsync(int pageIndex, int pageSize)
        {
            try
            {
                var departments = unitOfWork.DepartmentRepository.GetQuery();
                var pageEntities = await PaginatedList<Department>.CreateAsync(
                      departments.AsQueryable(),
                      pageIndex,
                      pageSize
                  );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<Department>>.Failure("Department not found");
                }
                var pageViewModels = new PaginatedList<Department>(
                      mapper.Map<List<Department>>(pageEntities),
                      pageEntities.TotalPages,
                      pageEntities.PageIndex,
                      pageSize
                  );

                return Result<List<Department>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<Department>>.Failure($"Error fetching departments: {ex.Message}");
            }
        }

        public async Task<Result<List<Department>>> GetDepartmentInOrganizationAsync( int userId)
        {
            try
            {
                var organizationResult = await organizationService.GetOrganizationIdByUser(userId);
                if(!organizationResult.IsSuccess)
                {
                    return Result<List<Department>>.Failure("Organization not found for the user.");
                }
                var organizationId = organizationResult.Data;
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .Where( d=> d.OrganizationId == organizationId)
                    .ToListAsync();
                if (department == null)
                {
                    return Result<List<Department>>.Failure("Department not found.");
                }
               

                return Result<List<Department>>.Success(department);
            }
            catch (Exception ex)
            {
                return Result<List<Department>>.Failure($"Error fetching department: {ex.Message}");
            }
        }

        public async Task<Result<List<Department>>> GetDepartmentsByOrganizationIdAsync(int organizationId)
        {
            try
            {
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .Where(d => d.OrganizationId == organizationId)
                    .ToListAsync();
                if (department == null)
                {
                    return Result<List<Department>>.Failure($"Department not found with Organization ID: {organizationId}");
                }
               return Result<List<Department>>.Success(department);
            }
            catch (Exception ex)
            {
                return Result<List<Department>>.Failure($"Error fetching department: {ex.Message}");
            }
        }

        public async Task<Result<List<Department>>> GetDepartmentsByUserId(int userId, string? keyword = null)
        {
            try
            {
                var departments = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Department)
                    .ToListAsync();
                if(departments == null)
                {
                    return Result<List<Department>>.Failure("Department not found");
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    departments = [.. departments.Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))];
                }
                return Result<List<Department>>.Success(departments);
            }
            catch (Exception ex)
            {
                return Result<List<Department>>.Failure($"Error fetching departments: {ex.Message}");
            }
        }

    }
}
