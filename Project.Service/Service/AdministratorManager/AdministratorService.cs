using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.AdministratorModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Project.Service.Service.AdministratorManager
{
    public class AdministratorService : IAdministratorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdministratorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<AdministratorViewModel>> AddAdministratorAsync(AdministratorAddModel administratorAdd)
        {
            try
            {
                var admin = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == administratorAdd.userId && !u.IsDeleted)
                    .FirstOrDefaultAsync();

                if (admin == null)
                {
                    return Result<AdministratorViewModel>.Failure("Người dùng không tồn tại hoặc đã bị xóa.");
                }

                var existingAdmin = await _unitOfWork.AdministratorRepository.GetQuery()
                    .Where(a => a.UserId == administratorAdd.userId &&
                               a.TrackingBookId == administratorAdd.trackingBookId &&
                               !a.IsDeleted)
                    .FirstOrDefaultAsync();

                if (existingAdmin != null)
                {
                    return Result<AdministratorViewModel>.Failure("Người kiểm duyệt đã tồn tại trong sổ theo dõi này.");
                }

                var administrator = new Administrator
                {
                    TrackingBookId = administratorAdd.trackingBookId,
                    UserId = administratorAdd.userId,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                };

                _unitOfWork.AdministratorRepository.Add(administrator);

                var rowsAffected = await _unitOfWork.SaveChangesAsync();

                if (rowsAffected == 0 || administrator.Id == 0)
                {
                    return Result<AdministratorViewModel>.Failure("Không thể lưu người kiểm duyệt vào cơ sở dữ liệu.");
                }

                var org = admin.OrganizationId.HasValue
                    ? await _unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => o.Id == admin.OrganizationId.Value)
                        .FirstOrDefaultAsync()
                    : null;

                var dept = admin.DeptId.HasValue
                    ? await _unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => d.Id == admin.DeptId.Value)
                        .FirstOrDefaultAsync()
                    : null;

                var administratorView = new AdministratorViewModel
                {
                    Id = administrator.Id,
                    Email = admin.Email,
                    Avatar = admin.Avatar,
                    OrganizationId = admin.OrganizationId,
                    OrganizationName = org?.Name ?? "Chưa xác định",
                    DeptId = admin.DeptId,
                    DepartmentName = dept?.Name ?? "Chưa xác định",
                    RoleName = admin.RoleName,
                    RoleDisplayName = admin.RoleDisplayName,
                    FullName = admin.FullName,
                    DisplayName = admin.DisplayName
                };

                return Result<AdministratorViewModel>.Success(administratorView);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<AdministratorViewModel>.Failure($"Lỗi cơ sở dữ liệu: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<AdministratorViewModel>.Failure($"Có lỗi xảy ra khi thêm người kiểm duyệt: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteAdministratorAsync(int administratorId, int trackingBookId)
        {
            try
            {
                var administrator = await _unitOfWork.AdministratorRepository.GetQuery()
                    .Where(a => a.UserId == administratorId && a.TrackingBookId == trackingBookId)
                    .FirstOrDefaultAsync();

                if (administrator == null)
                {
                    return Result<bool>.Failure("Administrator not found.");
                }

                administrator.IsDeleted = true;
                administrator.DeleteAt = DateTime.Now;
                _unitOfWork.AdministratorRepository.Update(administrator);

                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to delete administrator: {ex.Message}");
            }
        }

        public async Task<Result<List<AdministratorListModel>>> GetAllTrackingBookByAdministratorIdAsync(int administratorId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == administratorId && !u.IsDeleted)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return Result<List<AdministratorListModel>>.Failure("Người dùng không tồn tại hoặc đã bị xóa.");
                }

                var administrators = await _unitOfWork.AdministratorRepository.GetQuery()
                    .Where(a => a.UserId == administratorId && !a.IsDeleted)
                    .ToListAsync();

                if (!administrators.Any())
                {
                    return Result<List<AdministratorListModel>>.Success(new List<AdministratorListModel>());
                }

                var organizationName = user.OrganizationId.HasValue
                    ? await _unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => o.Id == user.OrganizationId.Value)
                        .Select(o => o.Name)
                        .FirstOrDefaultAsync()
                    : "Chưa xác định";

                var trackingBookIds = administrators.Select(a => a.TrackingBookId).ToList();
                var trackingBooks = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(t => trackingBookIds.Contains(t.Id))
                    .Select(t => new { t.Id, t.Name })
                    .ToDictionaryAsync(t => t.Id, t => t.Name);

                var list = new List<AdministratorListModel>();

                foreach (var administrator in administrators)
                {
                    var trackingBookName = trackingBooks.TryGetValue(administrator.TrackingBookId, out var name)
                        ? name
                        : "Không tìm thấy";

                    var ad = new AdministratorListModel
                    {
                        trackingBookName = trackingBookName,
                        organizationName = organizationName ?? "Chưa xác định"
                    };
                    list.Add(ad);
                }
                return Result<List<AdministratorListModel>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<AdministratorListModel>>.Failure($"Có lỗi xảy ra khi lấy danh sách sổ theo dõi: {ex.Message}");
            }
        }
    }
}
