using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Microsoft.Extensions.Logging;
using Project.Service.Service.Paginiated;

namespace Project.Service.Service.OrganizationManager.Organizations
{
    public class OrganizationService(IUnitOfWork unitOfWork, ILogger<OrganizationService> logger) : IOrganizationService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<OrganizationService> _logger = logger;

        public async Task<Result<Organization>> GetCurrentOrganizationIdByUser(int userId)
        {
            try
            {
                var organization = await _unitOfWork.AppUserRepository.GetQuery()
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
                _logger.LogError(ex, "Error getting current organization by user ID {UserId}", userId);
                return Result<Organization>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<Result<List<Organization>>> GetOrganizationByUser(int userId, string? keyword = null)
        {
            try
            {
                var organization = await _unitOfWork.AppUserRepository.GetQuery()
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
                _logger.LogError(ex, "Error getting organizations by user ID {UserId}", userId);
                return Result<List<Organization>>.Failure($"Error: {ex.Message}");
            }
        }
        public async Task<Result<int>> GetOrganizationIdByUser(int userId)
        {
            try
            {
                var organizationId = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == userId)
                    .Select(u => u.OrganizationId)
                    .FirstOrDefaultAsync();

                if (organizationId <= 0)
                {
                    return Result<int>.Failure("Organization not found.");
                }

                return Result<int>.Success((int)organizationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization ID by user ID {UserId}", userId);
                return Result<int>.Failure($"Error: {ex.Message}");
            }
        }

        // NEW CRUD Implementations

        public async Task<Result<Organization>> CreateOrganizationAsync(OrganizationCreateModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Result<Organization>.Failure("Tên tổ chức không được để trống.");
                }

                var organization = new Organization
                {
                    Name = model.Name,
                    Description = model.Description,
                    Status = model.Status,
                    CreatedDate = DateTimeOffset.UtcNow,
                    IsDeleted = false
                };

                _unitOfWork.OrganizationRepository.Add(organization);
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating organization.");
                return Result<Organization>.Failure($"Lỗi khi tạo tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> GetOrganizationByIdAsync(int organizationId)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<Organization>.Failure("Không tìm thấy tổ chức.");
                }
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization by ID {OrganizationId}", organizationId);
                return Result<Organization>.Failure($"Lỗi khi lấy thông tin tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<Organization>>> GetOrganizationsAsync(string searchTerm = null, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.OrganizationRepository.GetQuery().Where(o => !o.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(o => o.Name.Contains(searchTerm) || o.Description.Contains(searchTerm));
                }

                var paginatedList = await PaginatedList<Organization>.CreateAsync(query, pageIndex, pageSize);

                return Result<PaginatedList<Organization>>.Success(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizations with search term '{SearchTerm}', page {PageIndex}, page size {PageSize}", searchTerm, pageIndex, pageSize);
                return Result<PaginatedList<Organization>>.Failure($"Lỗi khi lấy danh sách tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> UpdateOrganizationAsync(int organizationId, OrganizationUpdateModel model)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<Organization>.Failure("Không tìm thấy tổ chức để cập nhật.");
                }

                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Result<Organization>.Failure("Tên tổ chức không được để trống.");
                }

                organization.Name = model.Name;
                organization.Description = model.Description;
                organization.Status = model.Status;
                organization.ModifiedDate = DateTimeOffset.UtcNow; // Sử dụng ModifiedDate như trong mã của bạn

                _unitOfWork.OrganizationRepository.Update(organization);
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<Organization>.Success(organization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organization with ID {OrganizationId}", organizationId);
                return Result<Organization>.Failure($"Lỗi khi cập nhật tổ chức: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteOrganizationAsync(int organizationId)
        {
            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return Result<bool>.Failure("Không tìm thấy tổ chức để xóa.");
                }

                // Soft delete
                organization.IsDeleted = true;
                organization.DeleteAt = DateTimeOffset.UtcNow; // Sử dụng DeleteAt như trong mã của bạn

                _unitOfWork.OrganizationRepository.Update(organization); // Mark as updated
                await _unitOfWork.SaveChangesAsync();

                // Đã bỏ tham số thứ hai (thông báo)
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting organization with ID {OrganizationId}", organizationId);
                return Result<bool>.Failure($"Lỗi khi xóa tổ chức: {ex.Message}");
            }
        }
    }
}
