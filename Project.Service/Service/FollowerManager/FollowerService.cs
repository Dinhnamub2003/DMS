using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.FollowerModel;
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
using Project.Model.Model.AdministratorModel;

namespace Project.Service.Service.FollowerManager
{
    public class FollowerService : IFollowerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FollowerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<FollowerViewModel>> AddFollowerAsync(FollowerAddModel followerAdd)
        {
            try
            {
                var fo = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == followerAdd.userId && !u.IsDeleted)
                    .FirstOrDefaultAsync();

                if (fo == null)
                {
                    return Result<FollowerViewModel>.Failure("Người dùng không tồn tại hoặc đã bị xóa.");
                }

                var existingFollower = await _unitOfWork.FollowerRepository.GetQuery()
                    .Where(a => a.UserId == followerAdd.userId &&
                               a.TrackingBookId == followerAdd.trackingBookId &&
                               !a.IsDeleted)
                    .FirstOrDefaultAsync();

                if (existingFollower != null)
                {
                    return Result<FollowerViewModel>.Failure("Người theo dõi đã tồn tại trong sổ theo dõi này.");
                }

                var follower = new Follower
                {
                    TrackingBookId = followerAdd.trackingBookId,
                    UserId = followerAdd.userId,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                };

                _unitOfWork.FollowerRepository.Add(follower);

                var rowsAffected = await _unitOfWork.SaveChangesAsync();

                if (rowsAffected == 0 || follower.Id == 0)
                {
                    return Result<FollowerViewModel>.Failure("Không thể lưu người theo dõi vào cơ sở dữ liệu.");
                }

                var org = fo.OrganizationId.HasValue
                    ? await _unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => o.Id == fo.OrganizationId.Value)
                        .FirstOrDefaultAsync()
                    : null;

                var dept = fo.DeptId.HasValue
                    ? await _unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => d.Id == fo.DeptId.Value)
                        .FirstOrDefaultAsync()
                    : null;

                var followerView = new FollowerViewModel
                {
                    Id = follower.Id,
                    Email = fo.Email,
                    Avatar = fo.Avatar,
                    OrganizationId = fo.OrganizationId,
                    OrganizationName = org?.Name ?? "Chưa xác định",
                    DeptId = fo.DeptId,
                    DepartmentName = dept?.Name ?? "Chưa xác định",
                    RoleName = fo.RoleName,
                    RoleDisplayName = fo.RoleDisplayName,
                    FullName = fo.FullName,
                    DisplayName = fo.DisplayName
                };

                return Result<FollowerViewModel>.Success(followerView);
            }
            catch (DbUpdateException dbEx)
            {
                return Result<FollowerViewModel>.Failure($"Lỗi cơ sở dữ liệu: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                return Result<FollowerViewModel>.Failure($"Có lỗi xảy ra khi thêm người theo dõi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteFollowerAsync(int followerId, int trackingBookId)
        {
            try
            {
                var follower = await _unitOfWork.FollowerRepository.GetQuery()
                    .Where(a => a.UserId == followerId && a.TrackingBookId == trackingBookId)
                    .FirstOrDefaultAsync();

                if (follower == null)
                {
                    return Result<bool>.Failure("Follower not found.");
                }

                follower.IsDeleted = true;
                follower.DeleteAt = DateTime.Now;
                _unitOfWork.FollowerRepository.Update(follower);

                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to delete follower: {ex.Message}");
            }
        }

        public async Task<Result<List<FollowerListModel>>> GetAllTrackingBookByFollowerIdAsync(int followerId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == followerId && !u.IsDeleted)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return Result<List<FollowerListModel>>.Failure("Người dùng không tồn tại hoặc đã bị xóa.");
                }

                var followers = await _unitOfWork.FollowerRepository.GetQuery()
                    .Where(a => a.UserId == followerId && !a.IsDeleted)
                    .ToListAsync();

                if (!followers.Any())
                {
                    return Result<List<FollowerListModel>>.Success(new List<FollowerListModel>());
                }

                var organizationName = user.OrganizationId.HasValue
                    ? await _unitOfWork.OrganizationRepository.GetQuery()
                        .Where(o => o.Id == user.OrganizationId.Value)
                        .Select(o => o.Name)
                        .FirstOrDefaultAsync()
                    : "Chưa xác định";

                var trackingBookIds = followers.Select(a => a.TrackingBookId).ToList();
                var trackingBooks = await _unitOfWork.TrackingBookRepository.GetQuery()
                    .Where(t => trackingBookIds.Contains(t.Id))
                    .Select(t => new { t.Id, t.Name })
                    .ToDictionaryAsync(t => t.Id, t => t.Name);

                var list = new List<FollowerListModel>();

                foreach (var follower in followers)
                {
                    var trackingBookName = trackingBooks.TryGetValue(follower.TrackingBookId, out var name)
                        ? name
                        : "Không tìm thấy";

                    var fo = new FollowerListModel
                    {
                        trackingBookName = trackingBookName,
                        organizationName = organizationName ?? "Chưa xác định"
                    };
                    list.Add(fo);
                }

                return Result<List<FollowerListModel>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<FollowerListModel>>.Failure($"Có lỗi xảy ra khi lấy danh sách sổ theo dõi: {ex.Message}");
            }
        }
    }
}
