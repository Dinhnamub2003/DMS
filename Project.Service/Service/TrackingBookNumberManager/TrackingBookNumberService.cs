using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.TrackingBookNumberModel;
using Project.Shared.Common;
using Project.Service.Service.DocumentTrackingBookManager;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Service.Service.TrackingBookNumberManager
{
	public class TrackingBookNumberService : ITrackingBookNumberService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IDocumentTrackingBookService _documentTrackingBookService;
		public TrackingBookNumberService(IUnitOfWork unitOfWork, IDocumentTrackingBookService documentTrackingBookService)
		{
			_unitOfWork = unitOfWork;
			_documentTrackingBookService = documentTrackingBookService;
		}











        public async Task<Result<int>> AutoExpireAsync()
        {
            try
            {
                var now = DateTime.UtcNow;
                var query = _unitOfWork.TrackingBookNumberRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.Status != NumberStatus.Expried && x.ExpriedDate <= now);
                var expired = await query.ToListAsync();
                if (!expired.Any())
                {
                    return Result<int>.Success(0);
                }
                foreach (var item in expired)
                {
                    item.Status = NumberStatus.Expried;
                    item.ModifiedDate = DateTimeOffset.UtcNow;
                    _unitOfWork.TrackingBookNumberRepository.Update(item);
                }
                var saved = await _unitOfWork.SaveChangesAsync();
                return Result<int>.Success(expired.Count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Lỗi khi auto expire: {ex.Message}");
            }
        }

        public async Task<Result<int>> ReassignMinExpiredNumberAsync(int trackingBookId, int newUserId)
        {
            try
            {
                // Kiểm tra quyền truy cập: user và tracking book phải cùng tổ chức
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(newUserId);
                if (user == null || !user.OrganizationId.HasValue)
                {
                    return Result<int>.Failure("Không tìm thấy thông tin người dùng hoặc tổ chức.");
                }

                var trackingBook = await _unitOfWork.TrackingBookRepository.GetByIdAsync(trackingBookId);
                if (trackingBook == null)
                {
                    return Result<int>.Failure("Không tìm thấy sổ công văn.");
                }

                // Kiểm tra cùng tổ chức
                if (user.OrganizationId.Value != trackingBook.OrganizationId)
                {
                    return Result<int>.Failure("Tổ chức của bạn không có sổ công văn này.");
                }

                // 1) Ưu tiên: lấy số đang Pending của đúng user hiện tại trong cùng sổ
                var userPending = await _unitOfWork.TrackingBookNumberRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.TrackingBookId == trackingBookId && x.UserId == newUserId && x.Status == NumberStatus.Pending)
                    .OrderBy(x => x.Number)
                    .FirstOrDefaultAsync();
                if (userPending != null)
                {
                    return Result<int>.Success(userPending.Number);
                }

                // 2) Nếu không có Pending, tìm số hết hạn nhỏ nhất
                var minExpired = await _unitOfWork.TrackingBookNumberRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.TrackingBookId == trackingBookId && x.Status == NumberStatus.Expried)
                    .OrderBy(x => x.Number)
                    .FirstOrDefaultAsync();
                if (minExpired != null)
                {
                    // Gán lại số hết hạn
                    minExpired.Status = NumberStatus.Pending;
                    minExpired.ExpriedDate = DateTime.UtcNow.AddMinutes(30);
                    minExpired.UserId = newUserId;
                    minExpired.ModifiedDate = DateTimeOffset.UtcNow;
                    _unitOfWork.TrackingBookNumberRepository.Update(minExpired);
                    await _unitOfWork.SaveChangesAsync();
                    return Result<int>.Success(minExpired.Number);
                }

                // 3) Nếu không có số hết hạn, tạo mới
                var countResult = await _documentTrackingBookService.CountByTrackingBookIdAsync(trackingBookId);
                if (!countResult.IsSuccess)
                {
                    return Result<int>.Failure(countResult.Error);
                }
                var computedNumber = countResult.Data + 1;

                var newEntity = new TrackingBookNumber
                {
                    TrackingBookId = trackingBookId,
                    ExpriedDate = DateTime.UtcNow.AddMinutes(30),
                    Status = NumberStatus.Pending,
                    Number = computedNumber,
                    UserId = newUserId,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow
                };
                _unitOfWork.TrackingBookNumberRepository.Add(newEntity);
                await _unitOfWork.SaveChangesAsync();
                return Result<int>.Success(computedNumber);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Lỗi khi gán lại số: {ex.Message}");
            }
        }

        public async Task<Result<bool>> CheckNumberExistsAsync(int userId, int trackingBookId, int number)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || !user.OrganizationId.HasValue)
                {
                    return Result<bool>.Failure("Không tìm thấy thông tin người dùng hoặc tổ chức.");
                }

                var trackingBook = await _unitOfWork.TrackingBookRepository.GetByIdAsync(trackingBookId);
                if (trackingBook == null)
                {
                    return Result<bool>.Failure("Không tìm thấy sổ công văn.");
                }

                // Kiểm tra cùng tổ chức
                if (user.OrganizationId.Value != trackingBook.OrganizationId)
                {
                    return Result<bool>.Failure("Tổ chức của bạn không có sổ công văn này.");
                }

                var trackingNumber = await _unitOfWork.TrackingBookNumberRepository.GetQuery()
                    .FirstOrDefaultAsync(x => !x.IsDeleted &&
                                  x.UserId == userId &&
                                  x.TrackingBookId == trackingBookId &&
                                  x.Number == number &&
                                  x.Status == NumberStatus.Pending);

                if (trackingNumber != null)
                {
                    // Cập nhật trạng thái thành Used
                    trackingNumber.Status = NumberStatus.Used;
                    trackingNumber.ModifiedDate = DateTimeOffset.UtcNow;
                    _unitOfWork.TrackingBookNumberRepository.Update(trackingNumber);
                    await _unitOfWork.SaveChangesAsync();
                    return Result<bool>.Success(true);
                }

                return Result<bool>.Success(false);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi kiểm tra số: {ex.Message}");
            }
        }




        //public async Task<Result<TrackingBookNumberViewModel>> CreateAsync(TrackingBookNumberAddModel model)
        //{
        //	try
        //	{
        //		// Tính số thứ tự từ DocumentTrackingBook theo TrackingBookId
        //		var countResult = await _documentTrackingBookService.CountByTrackingBookIdAsync(model.TrackingBookId);
        //		if (!countResult.IsSuccess)
        //		{
        //			return Result<TrackingBookNumberViewModel>.Failure(countResult.Error);
        //		}
        //		var computedNumber = (countResult.Data) + 1;

        //		var entity = new TrackingBookNumber
        //		{
        //			TrackingBookId = model.TrackingBookId,
        //			ExpriedDate = model.ExpriedDate == default ? DateTime.UtcNow.AddMinutes(30) : model.ExpriedDate,
        //			Status = model.Status ?? NumberStatus.Pending,
        //			Number = computedNumber,
        //			UserId = model.UserId,
        //			CreatedDate = DateTimeOffset.UtcNow,
        //			ModifiedDate = DateTimeOffset.UtcNow
        //		};
        //		_unitOfWork.TrackingBookNumberRepository.Add(entity);
        //		var saved = await _unitOfWork.SaveChangesAsync();
        //		if (saved == 0 || entity.Id == 0)
        //		{
        //			return Result<TrackingBookNumberViewModel>.Failure("Không thể tạo số sổ theo dõi.");
        //		}
        //		return Result<TrackingBookNumberViewModel>.Success(MapToViewModel(entity));
        //	}
        //	catch (Exception ex)
        //	{
        //		return Result<TrackingBookNumberViewModel>.Failure($"Lỗi khi tạo: {ex.Message}");
        //	}
        //}

        public async Task<Result<TrackingBookNumberViewModel>> GetByIdAsync(int id)
		{
			try
			{
				var entity = await _unitOfWork.TrackingBookNumberRepository.GetByIdAsync(id);
				if (entity == null || entity.IsDeleted)
				{
					return Result<TrackingBookNumberViewModel>.Failure("Không tìm thấy.");
				}
				return Result<TrackingBookNumberViewModel>.Success(MapToViewModel(entity));
			}
			catch (Exception ex)
			{
				return Result<TrackingBookNumberViewModel>.Failure($"Lỗi khi lấy: {ex.Message}");
			}
		}

		//public async Task<Result<bool>> UpdateAsync(int id, TrackingBookNumberUpdateModel model)
		//{
		//	try
		//	{
		//		var entity = await _unitOfWork.TrackingBookNumberRepository.GetByIdAsync(id);
		//		if (entity == null || entity.IsDeleted)
		//		{
		//			return Result<bool>.Failure("Không tìm thấy.");
		//		}
		//		if (model.ExpriedDate.HasValue) entity.ExpriedDate = model.ExpriedDate.Value;
		//		if (model.Status.HasValue) entity.Status = model.Status.Value;
		//		if (model.Number.HasValue) entity.Number = model.Number.Value;
		//		if (model.UserId.HasValue) entity.UserId = model.UserId.Value;
		//		entity.ModifiedDate = DateTimeOffset.UtcNow;
		//		_unitOfWork.TrackingBookNumberRepository.Update(entity);
		//		var saved = await _unitOfWork.SaveChangesAsync();
		//		return saved > 0 ? Result<bool>.Success(true) : Result<bool>.Failure("Không thể cập nhật.");
		//	}
		//	catch (Exception ex)
		//	{
		//		return Result<bool>.Failure($"Lỗi khi cập nhật: {ex.Message}");
		//	}
		//}

		//public async Task<Result<bool>> DeleteAsync(int id)
		//{
		//	try
		//	{
		//		var entity = await _unitOfWork.TrackingBookNumberRepository.GetByIdAsync(id);
		//		if (entity == null || entity.IsDeleted)
		//		{
		//			return Result<bool>.Failure("Không tìm thấy.");
		//		}
		//		entity.IsDeleted = true;
		//		entity.DeleteAt = DateTimeOffset.UtcNow;
		//		_unitOfWork.TrackingBookNumberRepository.Update(entity);
		//		var saved = await _unitOfWork.SaveChangesAsync();
		//		return saved > 0 ? Result<bool>.Success(true) : Result<bool>.Failure("Không thể xóa.");
		//	}
		//	catch (Exception ex)
		//	{
		//		return Result<bool>.Failure($"Lỗi khi xóa: {ex.Message}");
		//	}
		//}

		//public async Task<Result<bool>> UpdateStatusAsync(int id, NumberStatus status)
		//{
		//	try
		//	{
		//		var entity = await _unitOfWork.TrackingBookNumberRepository.GetByIdAsync(id);
		//		if (entity == null || entity.IsDeleted)
		//		{
		//			return Result<bool>.Failure("Không tìm thấy.");
		//		}
		//		entity.Status = status;
		//		entity.ModifiedDate = DateTimeOffset.UtcNow;
		//		_unitOfWork.TrackingBookNumberRepository.Update(entity);
		//		var saved = await _unitOfWork.SaveChangesAsync();
		//		return saved > 0 ? Result<bool>.Success(true) : Result<bool>.Failure("Không thể cập nhật trạng thái.");
		//	}
		//	catch (Exception ex)
		//	{
		//		return Result<bool>.Failure($"Lỗi khi cập nhật trạng thái: {ex.Message}");
		//	}
		//}

		private static TrackingBookNumberViewModel MapToViewModel(TrackingBookNumber entity)
		{
			return new TrackingBookNumberViewModel
			{
				Id = entity.Id,
				TrackingBookId = entity.TrackingBookId,
				ExpriedDate = entity.ExpriedDate,
				Status = entity.Status,
				Number = entity.Number,
				UserId = entity.UserId
			};
		}
	}
}


