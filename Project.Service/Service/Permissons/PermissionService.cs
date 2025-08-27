// Project.Service.Service.UserManager.Permissons/PermissionService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Model.Model.CommonModel;
using Project.Shared.Common;
using Project.Service.Service.Notifications;

namespace Project.Service.Service.Permissons
{

    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PermissionService> _logger;
        private readonly INotificationService _notificationService;
        private readonly PermissionNotificationOptions _notificationOptions;

        // Các role có quyền quản lý permission
        private readonly List<string> _adminRoles = new() { "ORG_LEADER", "ADMIN_ORG" };


        public PermissionService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<PermissionService> logger,
            INotificationService notificationService,
            IOptions<PermissionNotificationOptions> notificationOptions)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _notificationService = notificationService;
            _notificationOptions = notificationOptions.Value;
            
            // Debug logging để kiểm tra cấu hình
            _logger.LogInformation("PermissionService initialized with URLs:");
            _logger.LogInformation("BasePermissionUrl: {BaseUrl}", _notificationOptions.BasePermissionUrl);
            _logger.LogInformation("MyPermissionsUrl: {MyUrl}", _notificationOptions.MyPermissionsUrl);
            _logger.LogInformation("GrantedByMePermissionsUrl: {GrantedUrl}", _notificationOptions.GrantedByMePermissionsUrl);
        }

        public async Task<Result<bool>> GrantTemporaryPermissionAsync(int adminUserId, int targetUserId, int permissionId, DateTime toDatetime, string reason = null)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to grant permission {PermissionId} to user {UserId}",
                    adminUserId, permissionId, targetUserId);

                //// 1. Kiểm tra quyền admin
                //var canGrant = await CanGrantPermissionAsync(adminUserId, targetUserId, permissionId);
                //if (!canGrant.IsSuccess)
                //{
                //    return new Result<bool>
                //    {
                //        IsSuccess = false,
                //        Error = canGrant.Error
                //    };
                //}

                // 2. Kiểm tra thời gian hết hạn
                if (toDatetime <= DateTime.Now)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Thời gian hết hạn phải lớn hơn thời gian hiện tại."
                    };
                }

                // 3. Kiểm tra quyền hiện có
                var currentDateTime = DateTime.Now;

                var existingPermission = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .FirstOrDefaultAsync(up => up.UserId == targetUserId &&
                                              up.PermissionId == permissionId &&
                                              (up.IsForever ||
                                               up.FromDatetime <= currentDateTime &&
                                                (up.ToDatetime == null || up.ToDatetime >= currentDateTime)));

                if (existingPermission != null)
                {
                    var expiryInfo = existingPermission.IsForever ? "vĩnh viễn" :
                        existingPermission.ToDatetime?.ToString("dd/MM/yyyy HH:mm") ?? "không xác định";
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User đã có quyền này và sẽ hết hạn vào {expiryInfo}."
                    };
                }

                // 4. Tạo user permission mới
                var userPermission = new UserPermission
                {
                    UserId = targetUserId,
                    PermissionId = permissionId,
                    ProvideUser = adminUserId,
                    FromDatetime = DateTime.Now,
                    ToDatetime = toDatetime,
                    IsForever = false,
                    IsExpired = false,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = adminUserId,
                    ModifiedBy = adminUserId,
                    IsDeleted = false
                };

                _unitOfWork.UserPermissionRepository.Add(userPermission);
                await _unitOfWork.SaveChangesAsync();

                // Lấy thông tin chi tiết để tạo thông báo
                var adminUser = await GetUserWithRoleAsync(adminUserId);
                var targetUser = await GetUserWithRoleAsync(targetUserId);
                var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);

                var adminUserFullName = $"{adminUser?.FirstName} {adminUser?.LastName}";
                var targetUserFullName = $"{targetUser?.FirstName} {targetUser?.LastName}";
                var permissionDisplayName = permission?.DisplayName ?? "Không xác định";

                // Gửi thông báo đến người dùng được cấp quyền
                var notificationUrl = _notificationOptions.BasePermissionUrl;
                _logger.LogInformation("Creating PermissionGranted notification with URL: {Url}", notificationUrl);
                
                await _notificationService.CreateNotificationAsync(
                    targetUserId,
                    "PermissionGranted",
                    $"Bạn đã được cấp quyền '{permissionDisplayName}' đến ngày {toDatetime:dd/MM/yyyy HH:mm} bởi {adminUserFullName}.",
                    adminUserId,
                    permissionId,
                    "Permission",
                    notificationUrl
                );

                //// Gửi thông báo xác nhận cho admin
                //await _notificationService.CreateNotificationAsync(
                //    adminUserId,
                //    "PermissionGrantedConfirmation",
                //    $"Bạn đã cấp quyền '{permissionDisplayName}' cho {targetUserFullName} đến ngày {toDatetime:dd/MM/yyyy HH:mm}.",
                //    adminUserId,
                //    permissionId,
                //    "Permission",
                //    _notificationOptions.GrantedByMePermissionsUrl
                //);

                _logger.LogInformation("Admin {AdminId} successfully granted permission {PermissionId} to user {UserId} until {ExpiryDate}",
                    adminUserId, permissionId, targetUserId, toDatetime.ToString("dd/MM/yyyy HH:mm"));

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error granting temporary permission");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi gán quyền: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> RevokeTemporaryPermissionAsync(int adminUserId, int targetUserId, int permissionId)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to revoke permission {PermissionId} from user {UserId}",
                    adminUserId, permissionId, targetUserId);

                //// 1. Kiểm tra quyền admin
                var adminUser = await GetUserWithRoleAsync(adminUserId);
                //if (!IsAdminRole(adminUser?.Role?.Name))
                //{
                //    return new Result<bool>
                //    {
                //        IsSuccess = false,
                //        Error = "Bạn không có quyền thu hồi permission."
                //    };
                //}

                // 2. Tìm user permission
                var userPermission = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .FirstOrDefaultAsync(up => up.UserId == targetUserId &&
                                              up.PermissionId == permissionId &&
                                              !up.IsExpired);

                if (userPermission == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy quyền tạm thời để thu hồi."
                    };
                }

                // 3. Xóa cứng user permission
                _unitOfWork.UserPermissionRepository.Delete(userPermission);
                await _unitOfWork.SaveChangesAsync();

                // Lấy thông tin chi tiết để tạo thông báo
                var targetUser = await GetUserWithRoleAsync(targetUserId);
                var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);
                var adminUserFullName = $"{adminUser?.FirstName} {adminUser?.LastName}";
                var targetUserFullName = $"{targetUser?.FirstName} {targetUser?.LastName}";
                var permissionDisplayName = permission?.DisplayName ?? "Không xác định";

                // Gửi thông báo đến người dùng bị thu hồi quyền
                var notificationUrl = _notificationOptions.MyPermissionsUrl;
                _logger.LogInformation("Creating PermissionRevoked notification with URL: {Url}", notificationUrl);
                
                await _notificationService.CreateNotificationAsync(
                    targetUserId,
                    "PermissionRevoked",
                    $"Quyền '{permissionDisplayName}' của bạn đã bị thu hồi bởi {adminUserFullName}.",
                    adminUserId,
                    permissionId,
                    "Permission",
                    notificationUrl
                );

                //// Gửi thông báo xác nhận cho admin
                //await _notificationService.CreateNotificationAsync(
                //    adminUserId,
                //    "PermissionRevokedConfirmation",
                //    $"Bạn đã thu hồi quyền '{permissionDisplayName}' của {targetUserFullName}.",
                //    adminUserId,
                //    permissionId,
                //    "Permission",
                //    _notificationOptions.GrantedByMePermissionsUrl
                //);

                _logger.LogInformation("Admin {AdminId} successfully revoked permission {PermissionId} from user {UserId}",
                    adminUserId, permissionId, targetUserId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking temporary permission");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi thu hồi quyền: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserPermissionViewModel>>> GetUserTemporaryPermissionsAsync(int userId)
        {
            try
            {
                var userPermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.Permission)
                    .Include(up => up.User)
                    .Include(up => up.ProvideUserNavigation)
                    .Where(up => up.UserId == userId)
                    .OrderByDescending(up => up.CreatedDate)
                    .ToListAsync();

                var viewModels = userPermissions.Select(up => new UserPermissionViewModel
                {
                    Id = up.Id,
                    UserId = up.UserId,
                    UserName = up.User?.UserName,
                    UserFullName = $"{up.User?.FirstName} {up.User?.LastName}",
                    UserEmail = up.User?.Email,
                    PermissionId = up.PermissionId,
                    PermissionName = up.Permission?.DisplayName,
                    PermissionDescription = up.Permission?.Description,
                    GrantedBy = up.ProvideUser,
                    GrantedByName = $"{up.ProvideUserNavigation?.FirstName} {up.ProvideUserNavigation?.LastName}",
                    GrantedDate = up.FromDatetime,
                    ExpiryDate = up.ToDatetime,
                    IsForever = up.IsForever,
                    IsActive = !up.IsExpired && IsPermissionValidNow(up)
                }).ToList();

                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user temporary permissions for user {UserId}", userId);
                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách quyền tạm thời: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<PermissionViewModel>>> GetAvailablePermissionsForUserAsync(int userId)
        {
            try
            {
                var user = await GetUserWithRoleAsync(userId);
                if (user == null)
                {
                    return new Result<List<PermissionViewModel>>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy user."
                    };
                }

                // Lấy quyền từ role của user
                var rolePermissionCodes = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == user.RoleId && !rp.IsDeleted)
                    .Select(rp => rp.PermissionName)
                    .ToListAsync();

                var currentDateTime = DateTime.Now;

                var userPermissionIds = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Where(up => up.UserId == userId &&
                                !up.IsExpired &&
                                (up.IsForever ||
                                 up.FromDatetime <= currentDateTime &&
                                  (up.ToDatetime == null || up.ToDatetime >= currentDateTime)))
                    .Select(up => up.PermissionId)
                    .ToListAsync();

                // Lấy tất cả quyền trừ những quyền user đã có
                var availablePermissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => !rolePermissionCodes.Contains(p.Code) &&
                               !userPermissionIds.Contains(p.Id) &&
                               !p.IsDeleted)
                    .OrderBy(p => p.DisplayName)
                    .ToListAsync();

                var viewModels = availablePermissions.Select(p => new PermissionViewModel
                {
                    Id = p.Id,
                    Code = p.Code,
                    Name = p.DisplayName,
                    Description = p.Description
                }).ToList();

                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available permissions for user {UserId}", userId);
                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách quyền có thể gán: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> CanGrantPermissionAsync(int adminUserId, int targetUserId, int permissionId)
        {
            try
            {
                // 1. Kiểm tra admin có quyền không
                var adminUser = await GetUserWithRoleAsync(adminUserId);
                //if (!IsAdminRole(adminUser?.Role?.Name))
                //{
                //    return new Result<bool>
                //    {
                //        IsSuccess = false,
                //        Error = "Bạn không có quyền gán permission. Chỉ Org_leader và Admin_org mới có quyền này."
                //    };
                //}

                // 2. Kiểm tra không được tự gán quyền cho mình
                if (adminUserId == targetUserId)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không thể tự gán quyền cho chính mình."
                    };
                }

                // 3. Kiểm tra target user
                var targetUser = await GetUserWithRoleAsync(targetUserId);
                if (targetUser == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy user đích."
                    };
                }

                // 4. Không được gán quyền cho người cùng role admin
                if (IsAdminRole(targetUser.Role?.Name))
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không thể gán quyền cho người cùng cấp quản lý (Org_leader, Admin_org)."
                    };
                }

                // 5. Kiểm tra permission tồn tại
                var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);
                if (permission == null || permission.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Permission không tồn tại."
                    };
                }

                // 6. Kiểm tra user đã có quyền này trong role chưa
                var hasRolePermission = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .AnyAsync(rp => rp.RoleId == targetUser.RoleId &&
                                   rp.PermissionName == permission.Code &&
                                   !rp.IsDeleted);

                if (hasRolePermission)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User đã có quyền này trong role của họ. Không thể gán quyền tạm thời."
                    };
                }

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking grant permission capability");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi kiểm tra quyền gán: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserPermissionViewModel>>> GetExpiringPermissionsAsync(int daysBeforeExpiry = 7)
        {
            try
            {
                var expiryThreshold = DateTime.Now.AddDays(daysBeforeExpiry);

                var expiringPermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.User)
                    .Include(up => up.Permission)
                    .Include(up => up.ProvideUserNavigation)
                    .Where(up => !up.IsExpired &&
                                !up.IsForever &&
                                up.ToDatetime != null &&
                                up.ToDatetime <= expiryThreshold &&
                                up.ToDatetime > DateTime.Now)
                    .OrderBy(up => up.ToDatetime)
                    .ToListAsync();

                var viewModels = expiringPermissions.Select(up => new UserPermissionViewModel
                {
                    Id = up.Id,
                    UserId = up.UserId,
                    UserName = up.User?.UserName,
                    UserFullName = $"{up.User?.FirstName} {up.User?.LastName}",
                    UserEmail = up.User?.Email,
                    PermissionId = up.PermissionId,
                    PermissionName = up.Permission?.DisplayName,
                    PermissionDescription = up.Permission?.Description,
                    GrantedBy = up.ProvideUser,
                    GrantedByName = $"{up.ProvideUserNavigation?.FirstName} {up.ProvideUserNavigation?.LastName}",
                    GrantedDate = up.FromDatetime,
                    ExpiryDate = up.ToDatetime,
                    IsForever = up.IsForever,
                    IsActive = !up.IsExpired && IsPermissionValidNow(up)
                }).ToList();

                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expiring permissions");
                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách quyền sắp hết hạn: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> ExtendPermissionAsync(int adminUserId, int targetUserId, int permissionId, DateTime newToDatetime)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to extend permission {PermissionId} for user {UserId}",
                    adminUserId, permissionId, targetUserId);

                // Kiểm tra quyền admin
                var adminUser = await GetUserWithRoleAsync(adminUserId);
                //if (!IsAdminRole(adminUser?.Role?.Name))
                //{
                //    return new Result<bool>
                //    {
                //        IsSuccess = false,
                //        Error = "Bạn không có quyền gia hạn permission."
                //    };
                //}

                // Tìm user permission
                var userPermission = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .FirstOrDefaultAsync(up => up.UserId == targetUserId &&
                                              up.PermissionId == permissionId &&
                                              !up.IsExpired);

                if (userPermission == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy quyền tạm thời để gia hạn."
                    };
                }

                // Kiểm tra thời gian gia hạn
                if (newToDatetime <= DateTime.Now)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Thời gian gia hạn phải lớn hơn thời gian hiện tại."
                    };
                }

                // Cập nhật thời gian hết hạn
                var oldToDatetime = userPermission.ToDatetime;

                userPermission.ToDatetime = newToDatetime;
                userPermission.IsForever = false;
                userPermission.ModifiedDate = DateTimeOffset.UtcNow;
                userPermission.ModifiedBy = adminUserId;

                _unitOfWork.UserPermissionRepository.Update(userPermission);
                await _unitOfWork.SaveChangesAsync();

                var oldExpiryText = oldToDatetime?.ToString("dd/MM/yyyy HH:mm") ?? "không xác định";
                var newExpiryText = newToDatetime.ToString("dd/MM/yyyy HH:mm");

                // Lấy thông tin chi tiết để tạo thông báo
                var targetUser = await GetUserWithRoleAsync(targetUserId);
                var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);
                var adminUserFullName = $"{adminUser?.FirstName} {adminUser?.LastName}";
                var targetUserFullName = $"{targetUser?.FirstName} {targetUser?.LastName}";
                var permissionDisplayName = permission?.DisplayName ?? "Không xác định";

                // Gửi thông báo đến người dùng được gia hạn quyền
                var notificationUrl = _notificationOptions.MyPermissionsUrl;
                _logger.LogInformation("Creating PermissionExtended notification with URL: {Url}", notificationUrl);
                
                await _notificationService.CreateNotificationAsync(
                    targetUserId,
                    "PermissionExtended",
                    $"Quyền '{permissionDisplayName}' của bạn đã được gia hạn đến ngày {newToDatetime:dd/MM/yyyy HH:mm} bởi {adminUserFullName}.",
                    adminUserId,
                    permissionId,
                    "Permission",
                    notificationUrl
                );

                //// Gửi thông báo xác nhận cho admin
                //await _notificationService.CreateNotificationAsync(
                //    adminUserId,
                //    "PermissionExtendedConfirmation",
                //    $"Bạn đã gia hạn quyền '{permissionDisplayName}' cho {targetUserFullName} từ {oldExpiryText} đến {newExpiryText}.",
                //    adminUserId,
                //    permissionId,
                //    "Permission",
                //    _notificationOptions.GrantedByMePermissionsUrl
                //);

                _logger.LogInformation("Admin {AdminId} successfully extended permission {PermissionId} for user {UserId} from {OldExpiry} to {NewExpiry}",
                    adminUserId, permissionId, targetUserId, oldExpiryText, newExpiryText);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extending permission");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi gia hạn quyền: {ex.Message}"
                };
            }
        }

        public async Task<Result<int>> CleanupExpiredPermissionsAsync()
        {
            try
            {
                var expiredPermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.User)
                    .Include(up => up.Permission)
                    .Where(up => !up.IsExpired &&
                                !up.IsForever &&
                                up.ToDatetime != null &&
                                up.ToDatetime <= DateTime.Now)
                    .ToListAsync();

                // Xóa cứng các quyền hết hạn
                if (expiredPermissions.Any())
                {
                    foreach (var permission in expiredPermissions)
                    {
                        var systemUserId = 0;
                        var permissionDisplayName = permission.Permission?.DisplayName ?? "Không xác định";
                        var notificationUrl = _notificationOptions.MyPermissionsUrl;
                        _logger.LogInformation("Creating PermissionExpired notification with URL: {Url}", notificationUrl);
                        
                        await _notificationService.CreateNotificationAsync(
                            permission.UserId,
                            "PermissionExpired",
                            $"Quyền '{permissionDisplayName}' của bạn đã hết hạn và bị xóa khỏi hệ thống.",
                            systemUserId,
                            permission.PermissionId,
                            "Permission",
                            notificationUrl
                        );
                    }

                    _unitOfWork.UserPermissionRepository.DeleteRange(expiredPermissions);
                    await _unitOfWork.SaveChangesAsync();
                }

                _logger.LogInformation("Deleted {Count} expired permissions", expiredPermissions.Count);

                return new Result<int>
                {
                    IsSuccess = true,
                    Data = expiredPermissions.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting expired permissions");
                return new Result<int>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi xóa quyền hết hạn: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserPermissionViewModel>>> GetPermissionHistoryByAdminAsync(int adminUserId)
        {
            try
            {
                var permissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.User)
                    .Include(up => up.Permission)
                    .Include(up => up.ProvideUserNavigation)
                    .Where(up => up.ProvideUser == adminUserId)
                    .OrderByDescending(up => up.CreatedDate)
                    .ToListAsync();

                var viewModels = permissions.Select(up => new UserPermissionViewModel
                {
                    Id = up.Id,
                    UserId = up.UserId,
                    UserName = up.User?.UserName,
                    UserFullName = $"{up.User?.FirstName} {up.User?.LastName}",
                    UserEmail = up.User?.Email,
                    PermissionId = up.PermissionId,
                    PermissionName = up.Permission?.DisplayName,
                    PermissionDescription = up.Permission?.Description,
                    GrantedBy = up.ProvideUser,
                    GrantedByName = $"{up.ProvideUserNavigation?.FirstName} {up.ProvideUserNavigation?.LastName}",
                    GrantedDate = up.FromDatetime,
                    ExpiryDate = up.ToDatetime,
                    IsForever = up.IsForever,
                    IsActive = !up.IsExpired && IsPermissionValidNow(up)
                }).ToList();

                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting permission history for admin {AdminId}", adminUserId);
                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy lịch sử gán quyền: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserPermissionViewModel>>> GetAllActiveTemporaryPermissionsAsync()
        {
            try
            {
                var currentDateTime = DateTime.Now;

                var activePermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.User)
                    .Include(up => up.Permission)
                    .Include(up => up.ProvideUserNavigation)
                    .Where(up => !up.IsExpired &&
                                (up.IsForever ||
                                 up.FromDatetime <= currentDateTime &&
                                  (up.ToDatetime == null || up.ToDatetime >= currentDateTime)))
                    .OrderBy(up => up.ToDatetime)
                    .ToListAsync();

                var viewModels = activePermissions.Select(up => new UserPermissionViewModel
                {
                    Id = up.Id,
                    UserId = up.UserId,
                    UserName = up.User?.UserName,
                    UserFullName = $"{up.User?.FirstName} {up.User?.LastName}",
                    UserEmail = up.User?.Email,
                    PermissionId = up.PermissionId,
                    PermissionName = up.Permission?.DisplayName,
                    PermissionDescription = up.Permission?.Description,
                    GrantedBy = up.ProvideUser,
                    GrantedByName = $"{up.ProvideUserNavigation?.FirstName} {up.ProvideUserNavigation?.LastName}",
                    GrantedDate = up.FromDatetime,
                    ExpiryDate = up.ToDatetime,
                    IsForever = up.IsForever,
                    IsActive = true
                }).ToList();

                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all active temporary permissions");
                return new Result<List<UserPermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách quyền tạm thời đang hoạt động: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> HasPermissionAsync(int userId, string permissionCode)
        {
            try
            {
                var user = await GetUserWithRoleAsync(userId);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User không tồn tại."
                    };
                }

                // Lấy permission theo code
                var permission = await _unitOfWork.PermissionRepository.GetQuery()
                    .FirstOrDefaultAsync(p => p.Code == permissionCode && !p.IsDeleted);

                if (permission == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Permission không tồn tại."
                    };
                }

                // Kiểm tra quyền từ role
                var hasRolePermission = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .AnyAsync(rp => rp.RoleId == user.RoleId &&
                                   rp.PermissionName == permission.Code &&
                                   !rp.IsDeleted);

                if (hasRolePermission)
                {
                    return new Result<bool>
                    {
                        IsSuccess = true,
                        Data = true
                    };
                }

                var currentDateTime = DateTime.Now;

                var hasTemporaryPermission = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .AnyAsync(up => up.UserId == userId &&
                                   up.PermissionId == permission.Id &&
                                   !up.IsExpired &&
                                   (up.IsForever ||
                                    up.FromDatetime <= currentDateTime &&
                                     (up.ToDatetime == null || up.ToDatetime >= currentDateTime)));

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = hasTemporaryPermission
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission {PermissionCode} for user {UserId}", permissionCode, userId);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi kiểm tra quyền: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<PermissionViewModel>>> GetUserAllPermissionsAsync(int userId)
        {
            try
            {
                var user = await GetUserWithRoleAsync(userId);
                if (user == null)
                {
                    return new Result<List<PermissionViewModel>>
                    {
                        IsSuccess = false,
                        Error = "User không tồn tại."
                    };
                }

                // Lấy quyền từ role
                var rolePermissionNames = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == user.RoleId && !rp.IsDeleted)
                    .Select(rp => rp.PermissionName)
                    .ToListAsync();

                var rolePermissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => rolePermissionNames.Contains(p.Code) && !p.IsDeleted)
                    .ToListAsync();

                var currentDateTime = DateTime.Now;

                var temporaryPermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.Permission)
                    .Where(up => up.UserId == userId &&
                                !up.IsExpired &&
                                !up.Permission.IsDeleted &&
                                (up.IsForever ||
                                 up.FromDatetime <= currentDateTime &&
                                  (up.ToDatetime == null || up.ToDatetime >= currentDateTime)))
                    .Select(up => up.Permission)
                    .ToListAsync();

                // Gộp và loại bỏ duplicate
                var allPermissions = rolePermissions
                    .Union(temporaryPermissions)
                    .OrderBy(p => p.DisplayName)
                    .ToList();

                var viewModels = allPermissions.Select(p => new PermissionViewModel
                {
                    Id = p.Id,
                    Code = p.Code,
                    Name = p.DisplayName,
                    Description = p.Description
                }).ToList();

                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all permissions for user {UserId}", userId);
                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy tất cả quyền của user: {ex.Message}"
                };
            }
        }

        #region Private Helper Methods

        private async Task<AppUser> GetUserWithRoleAsync(int userId)
        {
            return await _unitOfWork.AppUserRepository.GetQuery()
                .Include(u => u.Role)
                .Include(u => u.Organization)
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        }

        private bool IsAdminRole(string roleName)
        {
            return !string.IsNullOrEmpty(roleName) && _adminRoles.Contains(roleName);
        }

        private async Task<bool> UserHasRolePermissionAsync(int userId, int permissionId)
        {
            var user = await GetUserWithRoleAsync(userId);
            if (user == null) return false;

            var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);
            if (permission == null) return false;

            return await _unitOfWork.RolePermissionRepository.GetQuery()
                .AnyAsync(rp => rp.RoleId == user.RoleId &&
                               rp.PermissionName == permission.Code &&
                               !rp.IsDeleted);
        }

        private async Task<bool> UserHasActiveTemporaryPermissionAsync(int userId, int permissionId)
        {
            var currentDateTime = DateTime.Now;

            return await _unitOfWork.UserPermissionRepository.GetQuery()
                .AnyAsync(up => up.UserId == userId &&
                               up.PermissionId == permissionId &&
                               !up.IsExpired &&
                               (up.IsForever ||
                                up.FromDatetime <= currentDateTime &&
                                 (up.ToDatetime == null || up.ToDatetime >= currentDateTime)));
        }

        private async Task<List<int>> GetUserRolePermissionIdsAsync(int userId)
        {
            var user = await GetUserWithRoleAsync(userId);
            if (user == null) return new List<int>();

            var rolePermissionCodes = await _unitOfWork.RolePermissionRepository.GetQuery()
                .Where(rp => rp.RoleId == user.RoleId && !rp.IsDeleted)
                .Select(rp => rp.PermissionName)
                .ToListAsync();

            return await _unitOfWork.PermissionRepository.GetQuery()
                .Where(p => rolePermissionCodes.Contains(p.Code) && !p.IsDeleted)
                .Select(p => p.Id)
                .ToListAsync();
        }

        private async Task<List<int>> GetUserActiveTemporaryPermissionIdsAsync(int userId)
        {
            var currentDateTime = DateTime.Now;

            return await _unitOfWork.UserPermissionRepository.GetQuery()
                .Where(up => up.UserId == userId &&
                            !up.IsExpired &&
                            (up.IsForever ||
                             up.FromDatetime <= currentDateTime &&
                              (up.ToDatetime == null || up.ToDatetime >= currentDateTime)))
                .Select(up => up.PermissionId)
                .ToListAsync();
        }

        private async Task<Permission> GetPermissionByCodeAsync(string permissionCode)
        {
            return await _unitOfWork.PermissionRepository.GetQuery()
                .FirstOrDefaultAsync(p => p.Code == permissionCode && !p.IsDeleted);
        }

        private async Task<Permission> GetPermissionByNameAsync(string permissionName)
        {
            return await _unitOfWork.PermissionRepository.GetQuery()
                .FirstOrDefaultAsync(p => p.DisplayName == permissionName && !p.IsDeleted);
        }

        private async Task<bool> IsValidExpiryDateAsync(DateTime? expiryDate, int maxDaysFromNow = 365)
        {
            if (expiryDate == null) return true;
            var maxExpiryDate = DateTime.Now.AddDays(maxDaysFromNow);
            return expiryDate > DateTime.Now && expiryDate <= maxExpiryDate;
        }

        private string FormatPermissionError(string action, string reason)
        {
            return $"Không thể {action}: {reason}";
        }

        private void LogPermissionAction(string action, int adminUserId, int? targetUserId, int? permissionId, bool success, string error = null)
        {
            if (success)
            {
                _logger.LogInformation("Permission {Action} successful - Admin: {AdminId}, Target: {TargetId}, Permission: {PermissionId}",
                    action, adminUserId, targetUserId, permissionId);
            }
            else
            {
                _logger.LogWarning("Permission {Action} failed - Admin: {AdminId}, Target: {TargetId}, Permission: {PermissionId}, Error: {Error}",
                    action, adminUserId, targetUserId, permissionId, error);
            }
        }

        /// <summary>
        /// Kiểm tra permission có hợp lệ với thời gian hiện tại không
        /// </summary>
        private bool IsPermissionValidNow(UserPermission permission)
        {
            if (permission.IsExpired) return false;
            if (permission.IsForever) return true;

            var now = DateTime.Now;
            return now >= permission.FromDatetime &&
                   (permission.ToDatetime == null || now <= permission.ToDatetime);
        }

        /// <summary>
        /// Lấy text mô tả thời gian hết hạn
        /// </summary>
        private string GetExpiryText(UserPermission permission)
        {
            if (permission.IsForever) return "Vĩnh viễn";
            if (permission.ToDatetime == null) return "Không xác định";
            return permission.ToDatetime.Value.ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>
        /// Lấy trạng thái của permission
        /// </summary>
        private string GetPermissionStatus(UserPermission permission)
        {
            if (permission.IsExpired) return "Hết hạn";
            if (!IsPermissionValidNow(permission)) return "Chưa có hiệu lực";

            if (permission.IsForever) return "Hoạt động (Vĩnh viễn)";

            var daysUntilExpiry = permission.ToDatetime?.Subtract(DateTime.Now).Days ?? 0;
            if (daysUntilExpiry <= 7) return "Sắp hết hạn";

            return "Hoạt động";
        }

        /// <summary>
        /// Kiểm tra user có thể được gán quyền không
        /// </summary>
        private async Task<bool> CanUserReceivePermissionAsync(int userId, int permissionId)
        {
            var user = await GetUserWithRoleAsync(userId);
            if (user == null) return false;

            // Không gán quyền cho admin roles
            if (IsAdminRole(user.Role?.Name)) return false;

            // Kiểm tra user chưa có quyền này trong role
            var hasRolePermission = await UserHasRolePermissionAsync(userId, permissionId);
            if (hasRolePermission) return false;

            // Kiểm tra user chưa có quyền tạm thời này
            var hasTemporaryPermission = await UserHasActiveTemporaryPermissionAsync(userId, permissionId);
            if (hasTemporaryPermission) return false;

            return true;
        }

        /// <summary>
        /// Lấy thông tin chi tiết về quyền
        /// </summary>
        private async Task<string> GetPermissionDetailsAsync(int permissionId)
        {
            var permission = await _unitOfWork.PermissionRepository.GetByIdAsync(permissionId);
            if (permission == null) return "Unknown Permission";

            return $"{permission.DisplayName} ({permission.Code})";
        }

        /// <summary>
        /// Lấy thông tin chi tiết về user
        /// </summary>
        private async Task<string> GetUserDetailsAsync(int userId)
        {
            var user = await GetUserWithRoleAsync(userId);
            if (user == null) return "Unknown User";

            return $"{user.FirstName} {user.LastName} ({user.Email})";
        }

        /// <summary>
        /// Validate thời gian gán quyền
        /// </summary>
        private bool ValidatePermissionDuration(DateTime fromDate, DateTime? toDate, bool isForever)
        {
            if (isForever) return true;
            if (toDate == null) return false;

            return fromDate < toDate && toDate > DateTime.Now;
        }

        /// <summary>
        /// Tính toán số ngày còn lại của quyền
        /// </summary>
        private int? CalculateDaysRemaining(UserPermission permission)
        {
            if (permission.IsForever || permission.ToDatetime == null) return null;
            if (permission.IsExpired) return 0;

            var daysRemaining = (permission.ToDatetime.Value - DateTime.Now).Days;
            return Math.Max(0, daysRemaining);
        }

        /// <summary>
        /// Kiểm tra quyền có sắp hết hạn không
        /// </summary>
        private bool IsPermissionExpiringSoon(UserPermission permission, int warningDays = 7)
        {
            if (permission.IsForever || permission.ToDatetime == null) return false;
            if (permission.IsExpired) return false;

            var daysRemaining = CalculateDaysRemaining(permission);
            return daysRemaining.HasValue && daysRemaining.Value <= warningDays;
        }

        #endregion

        /// <summary>
        /// Lấy quyền của user theo userId có phân trang
        /// </summary>
        public async Task<Result<PagingResponse<UserPermissionViewModel>>> GetUserPermissionsByUserIdPagedAsync(UserPermissionPagingRequest request)
        {
            try
            {
                _logger.LogInformation("Getting user permissions for user {UserId} with paging", request.UserId);

                // Lấy query cơ bản
                var query = _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.User)
                    .Include(up => up.Permission)
                    .Include(up => up.ProvideUserNavigation)
                    .Where(up => up.UserId == request.UserId && !up.IsDeleted);

                // Áp dụng các filter
                if (request.IsActive.HasValue)
                {
                    query = query.Where(up => up.IsExpired == !request.IsActive.Value);
                }

                if (request.IsExpired.HasValue)
                {
                    query = query.Where(up => up.IsExpired == request.IsExpired.Value);
                }

                if (request.IsForever.HasValue)
                {
                    query = query.Where(up => up.IsForever == request.IsForever.Value);
                }



                // Áp dụng search term
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.ToLower();
                    query = query.Where(up => 
                        up.Permission.DisplayName.ToLower().Contains(searchTerm) ||
                        up.Permission.Code.ToLower().Contains(searchTerm) ||
                        up.Permission.Description.ToLower().Contains(searchTerm) ||
                        up.ProvideUserNavigation.FirstName.ToLower().Contains(searchTerm) ||
                        up.ProvideUserNavigation.LastName.ToLower().Contains(searchTerm)
                    );
                }

                // Áp dụng sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "permissionname":
                            query = request.IsAscending 
                                ? query.OrderBy(up => up.Permission.DisplayName)
                                : query.OrderByDescending(up => up.Permission.DisplayName);
                            break;
                        case "granteddate":
                            query = request.IsAscending 
                                ? query.OrderBy(up => up.FromDatetime)
                                : query.OrderByDescending(up => up.FromDatetime);
                            break;
                        case "expirydate":
                            query = request.IsAscending 
                                ? query.OrderBy(up => up.ToDatetime)
                                : query.OrderByDescending(up => up.ToDatetime);
                            break;
                        case "grantedby":
                            query = request.IsAscending 
                                ? query.OrderBy(up => up.ProvideUserNavigation.FirstName)
                                : query.OrderByDescending(up => up.ProvideUserNavigation.FirstName);
                            break;
                        default:
                            query = query.OrderByDescending(up => up.FromDatetime);
                            break;
                    }
                }
                else
                {
                    // Default sorting
                    query = query.OrderByDescending(up => up.FromDatetime);
                }

                // Lấy tổng số records
                var totalCount = await query.CountAsync();

                // Áp dụng phân trang
                var items = await query
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();

                // Map sang ViewModel
                var viewModels = items.Select(up => new UserPermissionViewModel
                {
                    Id = up.Id,
                    UserId = up.UserId,
                    UserName = up.User.UserName,
                    UserFullName = up.User.FullName,
                    UserEmail = up.User.Email,
                    PermissionId = up.PermissionId,
                    PermissionName = up.Permission.DisplayName,
                    PermissionDescription = up.Permission.Description,
                    GrantedBy = up.ProvideUser,
                    GrantedByName = up.ProvideUserNavigation.FullName,
                    GrantedDate = up.FromDatetime,
                    ExpiryDate = up.ToDatetime,
                    IsForever = up.IsForever,
                    IsActive = !up.IsExpired && up.IsValidNow()
                }).ToList();

                // Tạo response phân trang
                var pagingResponse = new PagingResponse<UserPermissionViewModel>(
                    viewModels, 
                    request.PageIndex, 
                    request.PageSize, 
                    totalCount
                );

                return new Result<PagingResponse<UserPermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = pagingResponse
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions for user {UserId} with paging", request.UserId);
                return new Result<PagingResponse<UserPermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = "Có lỗi xảy ra khi lấy danh sách quyền của user"
                };
            }
        }
    }
}
