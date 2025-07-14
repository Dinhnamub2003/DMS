// Project.Service.Service.Notification/NotificationService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.NotificationModel;
using Project.Realtime.NotificationRealtime;
using Project.Service.Service.UserManager.Notifications;
using Project.Shared.Common;

namespace Project.Service.Service.UserManager.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext; // Để gửi thông báo real-time
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHubContext<NotificationHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<Result<NotificationViewModel>> CreateNotificationAsync(
            int userId,
            string type,
            string message,
            int createdBy,
            int? relatedEntityId = null,
            string relatedEntityType = null,
            string link = null)
        {
            try
            {
                var notification = new Data.Entity.Notification
                {
                    UserId = userId,
                    Type = type,
                    Message = message,
                    IsRead = false,
                    RelatedEntityId = relatedEntityId,
                    RelatedEntityType = relatedEntityType,
                    Link = link,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    IsDeleted = false
                };

                _unitOfWork.NotificationRepository.Add(notification); // Cần thêm NotificationRepository vào IUnitOfWork
                await _unitOfWork.SaveChangesAsync();

                var notificationViewModel = _mapper.Map<NotificationViewModel>(notification);

                // Gửi thông báo real-time đến người dùng cụ thể
                await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", notificationViewModel);

                _logger.LogInformation("Created and sent notification {NotificationId} to user {UserId} (Type: {Type})",
                    notification.Id, userId, type);

                return new Result<NotificationViewModel> { IsSuccess = true, Data = notificationViewModel };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification for user {UserId}", userId);
                return new Result<NotificationViewModel> { IsSuccess = false, Error = $"Error creating notification: {ex.Message}" };
            }
        }

        public async Task<Result<List<NotificationViewModel>>> GetUnreadNotificationsAsync(int userId)
        {
            try
            {
                var notifications = await _unitOfWork.NotificationRepository.GetQuery()
                    .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                    .OrderByDescending(n => n.CreatedDate)
                    .ToListAsync();

                var viewModels = _mapper.Map<List<NotificationViewModel>>(notifications);
                return new Result<List<NotificationViewModel>> { IsSuccess = true, Data = viewModels };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread notifications for user {UserId}", userId);
                return new Result<List<NotificationViewModel>> { IsSuccess = false, Error = $"Error getting unread notifications: {ex.Message}" };
            }
        }

        public async Task<Result<List<NotificationViewModel>>> GetAllNotificationsAsync(int userId, int page = 1, int pageSize = 20)
        {
            try
            {
                var notifications = await _unitOfWork.NotificationRepository.GetQuery()
                    .Where(n => n.UserId == userId && !n.IsDeleted)
                    .OrderByDescending(n => n.CreatedDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var viewModels = _mapper.Map<List<NotificationViewModel>>(notifications);
                return new Result<List<NotificationViewModel>> { IsSuccess = true, Data = viewModels };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all notifications for user {UserId}", userId);
                return new Result<List<NotificationViewModel>> { IsSuccess = false, Error = $"Error getting all notifications: {ex.Message}" };
            }
        }

        public async Task<Result<bool>> MarkAsReadAsync(int notificationId, int userId)
        {
            try
            {
                var notification = await _unitOfWork.NotificationRepository.GetQuery()
                    .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId && !n.IsDeleted);

                if (notification == null)
                {
                    return new Result<bool> { IsSuccess = false, Error = "Notification not found or does not belong to user." };
                }

                if (notification.IsRead)
                {
                    return new Result<bool> { IsSuccess = true, Data = true }; // Already read
                }

                notification.IsRead = true;
                notification.ModifiedDate = DateTimeOffset.UtcNow;
                notification.ModifiedBy = userId; // Người dùng tự đánh dấu đã đọc

                _unitOfWork.NotificationRepository.Update(notification);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Notification {NotificationId} marked as read by user {UserId}", notificationId, userId);

                return new Result<bool> { IsSuccess = true, Data = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read for user {UserId}", notificationId, userId);
                return new Result<bool> { IsSuccess = false, Error = $"Error marking notification as read: {ex.Message}" };
            }
        }

        public async Task<Result<bool>> MarkAllAsReadAsync(int userId)
        {
            try
            {
                var notifications = await _unitOfWork.NotificationRepository.GetQuery()
                    .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                    .ToListAsync();

                foreach (var notification in notifications)
                {
                    notification.IsRead = true;
                    notification.ModifiedDate = DateTimeOffset.UtcNow;
                    notification.ModifiedBy = userId;
                }

                if (notifications.Any())
                {
                    _unitOfWork.NotificationRepository.UpdateRange(notifications);
                    await _unitOfWork.SaveChangesAsync();
                }

                _logger.LogInformation("All notifications marked as read for user {UserId}", userId);

                return new Result<bool> { IsSuccess = true, Data = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all notifications as read for user {UserId}", userId);
                return new Result<bool> { IsSuccess = false, Error = $"Error marking all notifications as read: {ex.Message}" };
            }
        }
    }
}
