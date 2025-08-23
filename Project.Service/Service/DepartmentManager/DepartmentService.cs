using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.DepartmentModel;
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
    public class DepartmentService(IUnitOfWork unitOfWork, IMapper mapper, IOrganizationService organizationService, ILogger<DepartmentService> logger) : IDepartmentService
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
                    .Where(d => d.IsDeleted == false)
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

        // CRUD Methods

        public async Task<Result<List<Department>>> GetListDepartmentManagement(int userId)
        {
            try
            {
                var organizationId = unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.OrganizationId)
                    .FirstOrDefault();
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .IgnoreQueryFilters()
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
        public async Task<Result<DepartmentViewModel>> GetDepartmentByIdAsync(int id)
        {
            logger.LogInformation("Getting department by ID: {Id}", id);

            try
            {
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .Include(d => d.Organization)
                    .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

                if (department == null)
                {
                    return Result<DepartmentViewModel>.Failure("Không tìm thấy phòng ban");
                }

                var viewModel = mapper.Map<DepartmentViewModel>(department);

                // Get statistical info
                viewModel.UserCount = await unitOfWork.AppUserRepository.GetQuery()
                    .CountAsync(u => u.DeptId == department.Id && !u.IsDeleted);

                viewModel.CategoryCount = await unitOfWork.CategoryRepository.GetQuery()
                    .CountAsync(c => c.DeptId == department.Id && !c.IsDeleted);

                viewModel.DocumentCount = await unitOfWork.DocumentRepository.GetQuery()
                    .CountAsync(doc => doc.DeptId == department.Id && !doc.IsDeleted);

                // Get creator and modifier names
                var createdByUser = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == department.CreatedBy)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync();
                viewModel.CreatedByName = createdByUser ?? "Unknown";

                var modifiedByUser = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == department.ModifiedBy)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync();
                viewModel.ModifiedByName = modifiedByUser ?? "Unknown";

                logger.LogInformation("Successfully retrieved department: {Name}", department.Name);
                return Result<DepartmentViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting department by ID: {Id}", id);
                return Result<DepartmentViewModel>.Failure($"Lỗi khi lấy thông tin phòng ban: {ex.Message}");
            }
        }

        public async Task<Result<DepartmentViewModel>> CreateDepartmentAsync(DepartmentAddModel model, int createdBy)
        {
            logger.LogInformation("Creating department: {Name} by user {CreatedBy}", model.Name, createdBy);

            try
            {
                // Check if organization exists
                var organizationExists = await unitOfWork.OrganizationRepository.GetQuery()
                    .AnyAsync(o => o.Id == model.OrganizationId && !o.IsDeleted);

                if (!organizationExists)
                {
                    return Result<DepartmentViewModel>.Failure("Tổ chức không tồn tại");
                }

                // Check if department name already exists in the same organization
                var existingDepartment = await unitOfWork.DepartmentRepository.GetQuery()
                    .AnyAsync(d => d.Name == model.Name && d.OrganizationId == model.OrganizationId && !d.IsDeleted);

                if (existingDepartment)
                {
                    return Result<DepartmentViewModel>.Failure("Tên phòng ban đã tồn tại trong tổ chức này");
                }

                var department = new Department
                {
                    Name = model.Name,
                    Description = model.Description,
                    OrganizationId = model.OrganizationId,
                    Status = model.Status,
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    CreatedDate = DateTimeOffset.Now,
                    ModifiedDate = DateTimeOffset.Now,
                    IsDeleted = false
                };

                unitOfWork.DepartmentRepository.Add(department);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully created department: {Name} with ID: {Id}", department.Name, department.Id);

                // Return the created department
                var result = await GetDepartmentByIdAsync(department.Id);
                return result;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating department: {Name}", model.Name);
                return Result<DepartmentViewModel>.Failure($"Lỗi khi tạo phòng ban: {ex.Message}");
            }
        }

        public async Task<Result<DepartmentViewModel>> UpdateDepartmentAsync(DepartmentUpdateModel model, int modifiedBy)
        {
            logger.LogInformation("Updating department ID: {Id} by user {ModifiedBy}", model.Id, modifiedBy);

            try
            {
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.Id == model.Id && !d.IsDeleted);

                if (department == null)
                {
                    return Result<DepartmentViewModel>.Failure("Không tìm thấy phòng ban");
                }

                // Check if organization exists
                var organizationExists = await unitOfWork.OrganizationRepository.GetQuery()
                    .AnyAsync(o => o.Id == model.OrganizationId && !o.IsDeleted);

                if (!organizationExists)
                {
                    return Result<DepartmentViewModel>.Failure("Tổ chức không tồn tại");
                }

                // Check if department name already exists in the same organization (exclude current department)
                var existingDepartment = await unitOfWork.DepartmentRepository.GetQuery()
                    .AnyAsync(d => d.Name == model.Name && d.OrganizationId == model.OrganizationId && 
                                  d.Id != model.Id && !d.IsDeleted);

                if (existingDepartment)
                {
                    return Result<DepartmentViewModel>.Failure("Tên phòng ban đã tồn tại trong tổ chức này");
                }

                // Update department
                department.Name = model.Name;
                department.Description = model.Description;
                department.OrganizationId = model.OrganizationId;
                department.Status = model.Status;
                department.ModifiedBy = modifiedBy;
                department.ModifiedDate = DateTimeOffset.Now;

                unitOfWork.DepartmentRepository.Update(department);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully updated department: {Name} with ID: {Id}", department.Name, department.Id);

                // Return the updated department
                var result = await GetDepartmentByIdAsync(department.Id);
                return result;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating department ID: {Id}", model.Id);
                return Result<DepartmentViewModel>.Failure($"Lỗi khi cập nhật phòng ban: {ex.Message}");
            }
        }

        public async Task<Result<bool>> CanDeleteDepartmentAsync(int id, int createdBy)
        {
            try
            {
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

                if (department == null)
                {
                    return Result<bool>.Failure("Không tìm thấy phòng ban");
                }

                // Lấy danh sách user còn hoạt động trong phòng ban
                var activeUsers = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.DeptId == id && !u.IsDeleted)
                    .ToListAsync();

                // Nếu không còn ai hoặc chỉ còn người tạo
                if (activeUsers.Count == 0 ||
                    (activeUsers.Count == 1 && activeUsers[0].CreatedBy == createdBy))
                {
                    return Result<bool>.Success(true);
                }

                return Result<bool>.Failure("Không thể xóa phòng ban vì vẫn còn nhân viên");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error checking if department can be deleted: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi kiểm tra khả năng xóa phòng ban: {ex.Message}");
            }
        }


        public async Task<Result<bool>> SoftDeleteDepartmentAsync(int id, int deletedBy)
        {
            logger.LogInformation("Soft deleting department ID: {Id} by user {DeletedBy}", id, deletedBy);

            try
            {
                // Check if department can be deleted
                var canDeleteResult = await CanDeleteDepartmentAsync(id, deletedBy);
                if (!canDeleteResult.IsSuccess)
                {
                    return canDeleteResult;
                }

                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

                if (department == null)
                {
                    return Result<bool>.Failure("Không tìm thấy phòng ban");
                }

                // Soft delete the department
                department.IsDeleted = true;
                department.DeleteAt = DateTimeOffset.Now;
                department.ModifiedBy = deletedBy;
                department.ModifiedDate = DateTimeOffset.Now;

                unitOfWork.DepartmentRepository.Update(department);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully soft deleted department: {Name} with ID: {Id}", department.Name, department.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error soft deleting department ID: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi xóa phòng ban: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RestoreDepartmentAsync(int id, int restoredBy)
        {
            logger.LogInformation("Restoring department ID: {Id} by user {RestoredBy}", id, restoredBy);

            try
            {
                var department = await unitOfWork.DepartmentRepository.GetQuery()
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(d => d.Id == id && d.IsDeleted);

                if (department == null)
                {
                    return Result<bool>.Failure("Không tìm thấy phòng ban đã xóa");
                }

                // Check if department name conflicts with existing departments in the same organization
                var existingDepartment = await unitOfWork.DepartmentRepository.GetQuery()
                    .AnyAsync(d => d.Name == department.Name && d.OrganizationId == department.OrganizationId && 
                                  d.Id != id && !d.IsDeleted);

                if (existingDepartment)
                {
                    return Result<bool>.Failure("Không thể khôi phục vì tên phòng ban đã tồn tại trong tổ chức này");
                }

                // Restore the department
                department.IsDeleted = false;
                department.DeleteAt = null;
                department.ModifiedBy = restoredBy;
                department.ModifiedDate = DateTimeOffset.Now;

                unitOfWork.DepartmentRepository.Update(department);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully restored department: {Name} with ID: {Id}", department.Name, department.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error restoring department ID: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi khôi phục phòng ban: {ex.Message}");
            }
        }

    }
}
