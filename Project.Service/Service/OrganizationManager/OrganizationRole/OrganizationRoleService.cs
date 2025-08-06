// Project.Service.Service.OrganizationRoles/OrganizationRoleService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Shared.Common;
using Project.Service.Service.Notifications;
using Project.Model.Model.OrganizationRole;

namespace Project.Service.Service.OrganizationRoles
{
    public class OrganizationRoleService : IOrganizationRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OrganizationRoleService> _logger;
        private readonly INotificationService _notificationService;

        // Các role có quyền quản lý role trong tổ chức
        private readonly List<string> _organizationAdminRoles = new() { "Org_leader", "Admin_org" };

        public OrganizationRoleService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<OrganizationRoleService> logger,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task<Result<bool>> CreateCustomRoleAsync(int adminUserId, CreateCustomRoleRequest request)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to create custom role {RoleName} for organization {OrgId}",
                    adminUserId, request.Name, request.OrganizationId);

                // 1. Kiểm tra quyền admin
                var canManage = await CanManageRoleAsync(adminUserId, request.OrganizationId);
                if (!canManage.IsSuccess || !canManage.Data)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền tạo role cho tổ chức này."
                    };
                }

                // 2. Kiểm tra tên role đã tồn tại chưa
                var existingRole = await _unitOfWork.AppRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(r => r.Name == request.Name && !r.IsDeleted);

                if (existingRole != null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"Role với tên '{request.Name}' đã tồn tại."
                    };
                }

                // 3. Kiểm tra organization tồn tại
                var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(request.OrganizationId);
                if (organization == null || organization.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Tổ chức không tồn tại."
                    };
                }

                // 4. Tạo role mới
                var newRole = new AppRole
                {
                    Name = request.Name,
                    DisplayName = request.DisplayName ?? request.Name,
                    Description = request.Description,
                    IsCustom = true,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = adminUserId,
                    ModifiedBy = adminUserId,
                    IsDeleted = false
                };

                _unitOfWork.AppRoleRepository.Add(newRole);
                await _unitOfWork.SaveChangesAsync();

                // 5. Tạo liên kết OrganizationRole
                var organizationRole = new OrganizationRole
                {
                    OrganizationId = request.OrganizationId,
                    RoleId = newRole.Id,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = adminUserId,
                    ModifiedBy = adminUserId,
                    IsDeleted = false
                };

                _unitOfWork.OrganizationRoleRepository.Add(organizationRole);

                // 6. Thêm permissions nếu có
                if (request.PermissionIds?.Any() == true)
                {
                    var validPermissions = await _unitOfWork.PermissionRepository.GetQuery()
                        .Where(p => request.PermissionIds.Contains(p.Id) && !p.IsDeleted)
                        .ToListAsync();

                    foreach (var permission in validPermissions)
                    {
                        var rolePermission = new RolePermission
                        {
                            RoleId = newRole.Id,
                            PermissionId = permission.Id,
                            RoleName = newRole.Name,
                            PermissionName = permission.Code,
                            CreatedDate = DateTimeOffset.UtcNow,
                            ModifiedDate = DateTimeOffset.UtcNow,
                            CreatedBy = adminUserId,
                            ModifiedBy = adminUserId,
                            IsDeleted = false
                        };

                        _unitOfWork.RolePermissionRepository.Add(rolePermission);
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully created custom role {RoleId} for organization {OrgId}",
                    adminUserId, newRole.Id, request.OrganizationId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating custom role");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi tạo role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> UpdateCustomRoleAsync(int adminUserId, int roleId, UpdateCustomRoleRequest request)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to update role {RoleId}", adminUserId, roleId);

                // 1. Lấy role và kiểm tra
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                if (!role.IsCustom)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Chỉ có thể chỉnh sửa role tùy chỉnh."
                    };
                }

                // 2. Lấy organization của role
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                if (organizationRole == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy thông tin tổ chức của role."
                    };
                }

                // 3. Kiểm tra quyền
                var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                if (!canManage.IsSuccess || !canManage.Data)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền chỉnh sửa role này."
                    };
                }

                // 4. Cập nhật thông tin role
                if (!string.IsNullOrEmpty(request.DisplayName))
                    role.DisplayName = request.DisplayName;

                if (!string.IsNullOrEmpty(request.Description))
                    role.Description = request.Description;

                role.ModifiedDate = DateTimeOffset.UtcNow;
                role.ModifiedBy = adminUserId;

                _unitOfWork.AppRoleRepository.Update(role);

                // 5. Cập nhật permissions nếu có
                if (request.PermissionIds != null)
                {
                    await UpdateRolePermissionsInternalAsync(roleId, request.PermissionIds, adminUserId);
                }

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully updated role {RoleId}", adminUserId, roleId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating custom role");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi cập nhật role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> DeleteCustomRoleAsync(int adminUserId, int roleId)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to delete role {RoleId}", adminUserId, roleId);

                // 1. Lấy role và kiểm tra
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                if (!role.IsCustom)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Chỉ có thể xóa role tùy chỉnh."
                    };
                }

                // 2. Lấy organization của role
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                if (organizationRole == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy thông tin tổ chức của role."
                    };
                }

                // 3. Kiểm tra quyền
                var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                if (!canManage.IsSuccess || !canManage.Data)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền xóa role này."
                    };
                }

                // 4. Kiểm tra có user nào đang sử dụng role này không
                var usersWithRole = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.RoleId == roleId && !u.IsDeleted)
                    .CountAsync();

                if (usersWithRole > 0)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"Không thể xóa role vì đang có {usersWithRole} người dùng sử dụng role này."
                    };
                }

                // 5. Soft delete role và các liên kết
                role.IsDeleted = true;
                role.DeleteAt = DateTimeOffset.UtcNow;
                role.ModifiedDate = DateTimeOffset.UtcNow;
                role.ModifiedBy = adminUserId;

                organizationRole.IsDeleted = true;
                organizationRole.DeleteAt = DateTimeOffset.UtcNow;
                organizationRole.ModifiedDate = DateTimeOffset.UtcNow;
                organizationRole.ModifiedBy = adminUserId;

                // 6. Soft delete role permissions
                var rolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                    .ToListAsync();

                foreach (var rp in rolePermissions)
                {
                    rp.IsDeleted = true;
                    rp.DeleteAt = DateTimeOffset.UtcNow;
                    rp.ModifiedDate = DateTimeOffset.UtcNow;
                    rp.ModifiedBy = adminUserId;
                }

                _unitOfWork.AppRoleRepository.Update(role);
                _unitOfWork.OrganizationRoleRepository.Update(organizationRole);
                _unitOfWork.RolePermissionRepository.UpdateRange(rolePermissions);

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully deleted role {RoleId}", adminUserId, roleId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting custom role");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi xóa role: {ex.Message}"
                };
            }
        }

        public async Task<Result<CustomRoleViewModel>> GetCustomRoleByIdAsync(int roleId)
        {
            try
            {
                // Lấy role cơ bản
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<CustomRoleViewModel>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // Lấy permissions của role với thông tin chi tiết
                var rolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                    .Include(rp => rp.Permission)
                    .Where(rp => !rp.Permission.IsDeleted)
                    .Select(rp => new PermissionViewModel
                    {
                        Id = rp.Permission.Id,
                        Code = rp.Permission.Code,
                        Name = rp.Permission.DisplayName,
                        Description = rp.Permission.Description
                    })
                    .ToListAsync();

                // Lấy thông tin organization (nếu là custom role)
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .Include(or => or.Organization)
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                var createdByUser = await _unitOfWork.AppUserRepository.GetByIdAsync(role.CreatedBy);
                var userCount = await _unitOfWork.AppUserRepository.GetQuery()
                    .CountAsync(u => u.RoleId == roleId && !u.IsDeleted);

                var viewModel = new CustomRoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name,
                    DisplayName = role.DisplayName,
                    Description = role.Description,
                    IsCustom = role.IsCustom,
                    OrganizationId = organizationRole?.OrganizationId ?? 0,
                    OrganizationName = organizationRole?.Organization?.Name ?? "N/A",
                    UserCount = userCount,
                    PermissionCount = rolePermissions.Count,
                    CreatedDate = role.CreatedDate,
                    CreatedByName = createdByUser != null ? $"{createdByUser.FirstName} {createdByUser.LastName}" : "N/A",
                    Permissions = rolePermissions // Đảm bảo permissions được gán
                };

                return new Result<CustomRoleViewModel>
                {
                    IsSuccess = true,
                    Data = viewModel
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting custom role by id {RoleId}", roleId);
                return new Result<CustomRoleViewModel>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy thông tin role: {ex.Message}"
                };
            }
        }


        public async Task<Result<List<CustomRoleViewModel>>> GetRolesByOrganizationAsync(int organizationId)
        {
            try
            {
                // Lấy tất cả role IDs mà users trong organization này đang sử dụng
                var roleIdsInUse = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted && u.RoleId.HasValue)
                    .Select(u => u.RoleId.Value)
                    .Distinct()
                    .ToListAsync();

                // Lấy thông tin chi tiết của tất cả roles (bao gồm system roles và custom roles)
                var roles = await _unitOfWork.AppRoleRepository.GetQuery()
                    .Where(r => roleIdsInUse.Contains(r.Id) && !r.IsDeleted)
                    .ToListAsync();

                var viewModels = new List<CustomRoleViewModel>();

                foreach (var role in roles)
                {
                    // Lấy thông tin người tạo
                    var createdByUser = await _unitOfWork.AppUserRepository.GetByIdAsync(role.CreatedBy);

                    // Đếm số user đang sử dụng role này trong organization
                    var userCount = await _unitOfWork.AppUserRepository.GetQuery()
                        .CountAsync(u => u.RoleId == role.Id && u.OrganizationId == organizationId && !u.IsDeleted);

                    // Lấy permissions của role này
                    var rolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
                        .Where(rp => rp.RoleId == role.Id && !rp.IsDeleted)
                        .Include(rp => rp.Permission)
                        .Where(rp => !rp.Permission.IsDeleted)
                        .Select(rp => new PermissionViewModel
                        {
                            Id = rp.Permission.Id,
                            Code = rp.Permission.Code,
                            Name = rp.Permission.DisplayName,
                            Description = rp.Permission.Description
                        })
                        .ToListAsync();

                    // Lấy tên organization
                    var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);

                    var viewModel = new CustomRoleViewModel
                    {
                        Id = role.Id,
                        Name = role.Name,
                        DisplayName = role.DisplayName,
                        Description = role.Description,
                        IsCustom = role.IsCustom,
                        OrganizationId = organizationId,
                        OrganizationName = organization?.Name ?? "N/A",
                        UserCount = userCount,
                        PermissionCount = rolePermissions.Count,
                        CreatedDate = role.CreatedDate,
                        CreatedByName = createdByUser != null ? $"{createdByUser.FirstName} {createdByUser.LastName}" : "N/A",
                        Permissions = rolePermissions
                    };

                    viewModels.Add(viewModel);
                }

                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = true,
                    Data = viewModels.OrderBy(r => r.Name).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting roles by organization {OrgId}", organizationId);
                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách role: {ex.Message}"
                };
            }
        }


        public async Task<Result<List<CustomRoleViewModel>>> GetCustomRolesByOrganizationAsync(int organizationId)
        {
            try
            {
                var result = await GetRolesByOrganizationAsync(organizationId);
                if (!result.IsSuccess)
                    return result;

                var customRoles = result.Data.Where(r => r.IsCustom).ToList();

                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = true,
                    Data = customRoles
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting custom roles by organization {OrgId}", organizationId);
                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách role tùy chỉnh: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> AddPermissionsToRoleAsync(int adminUserId, int roleId, List<int> permissionIds)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to add permissions to role {RoleId}", adminUserId, roleId);

                // 1. Kiểm tra role
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // 2. Kiểm tra quyền quản lý
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                if (organizationRole != null)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }

                // 3. Lấy permissions hợp lệ
                var validPermissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => permissionIds.Contains(p.Id) && !p.IsDeleted)
                    .ToListAsync();

                if (!validPermissions.Any())
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy permission hợp lệ nào."
                    };
                }

                // 4. Kiểm tra permissions đã tồn tại
                var existingPermissionIds = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                    .Select(rp => rp.PermissionId)
                    .ToListAsync();

                var newPermissions = validPermissions.Where(p => !existingPermissionIds.Contains(p.Id)).ToList();

                // 5. Thêm permissions mới
                foreach (var permission in newPermissions)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permission.Id,
                        RoleName = role.Name,
                        PermissionName = permission.Code,
                        CreatedDate = DateTimeOffset.UtcNow,
                        ModifiedDate = DateTimeOffset.UtcNow,
                        CreatedBy = adminUserId,
                        ModifiedBy = adminUserId,
                        IsDeleted = false
                    };

                    _unitOfWork.RolePermissionRepository.Add(rolePermission);
                }

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully added {Count} permissions to role {RoleId}",
                    adminUserId, newPermissions.Count, roleId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding permissions to role");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi thêm quyền vào role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> RemovePermissionsFromRoleAsync(int adminUserId, int roleId, List<int> permissionIds)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to remove permissions from role {RoleId}", adminUserId, roleId);

                // 1. Kiểm tra role
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // 2. Kiểm tra quyền quản lý
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                if (organizationRole != null)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }

                // 3. Tìm và xóa role permissions
                var rolePermissionsToRemove = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == roleId &&
                                permissionIds.Contains(rp.PermissionId) &&
                                !rp.IsDeleted)
                    .ToListAsync();

                if (!rolePermissionsToRemove.Any())
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Không tìm thấy permission nào để xóa."
                    };
                }

                // 4. Soft delete role permissions
                foreach (var rolePermission in rolePermissionsToRemove)
                {
                    rolePermission.IsDeleted = true;
                    rolePermission.DeleteAt = DateTimeOffset.UtcNow;
                    rolePermission.ModifiedDate = DateTimeOffset.UtcNow;
                    rolePermission.ModifiedBy = adminUserId;
                }

                _unitOfWork.RolePermissionRepository.UpdateRange(rolePermissionsToRemove);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully removed {Count} permissions from role {RoleId}",
                    adminUserId, rolePermissionsToRemove.Count, roleId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing permissions from role");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi xóa quyền khỏi role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> UpdateRolePermissionsAsync(int adminUserId, int roleId, List<int> permissionIds)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to update permissions for role {RoleId}", adminUserId, roleId);

                // 1. Kiểm tra role
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // 2. Kiểm tra quyền quản lý
                var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                if (organizationRole != null)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }

                // 3. Cập nhật permissions
                await UpdateRolePermissionsInternalAsync(roleId, permissionIds, adminUserId);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Admin {AdminId} successfully updated permissions for role {RoleId}", adminUserId, roleId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role permissions");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi cập nhật quyền role: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<PermissionViewModel>>> GetRolePermissionsAsync(int roleId)
        {
            try
            {
                var rolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Include(rp => rp.Permission)
                    .Where(rp => rp.RoleId == roleId && !rp.IsDeleted && !rp.Permission.IsDeleted)
                    .Select(rp => new PermissionViewModel
                    {
                        Id = rp.Permission.Id,
                        Code = rp.Permission.Code,
                        Name = rp.Permission.DisplayName,
                        Description = rp.Permission.Description
                    })
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = rolePermissions
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role permissions for role {RoleId}", roleId);
                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy quyền của role: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<PermissionViewModel>>> GetAvailablePermissionsForRoleAsync(int roleId)
        {
            try
            {
                // Lấy các permission đã có của role
                var existingPermissionIds = await _unitOfWork.RolePermissionRepository.GetQuery()
                    .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                    .Select(rp => rp.PermissionId)
                    .ToListAsync();

                // Lấy các permission chưa có
                var availablePermissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => !existingPermissionIds.Contains(p.Id) && !p.IsDeleted)
                    .Select(p => new PermissionViewModel
                    {
                        Id = p.Id,
                        Code = p.Code,
                        Name = p.DisplayName,
                        Description = p.Description
                    })
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = availablePermissions
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available permissions for role {RoleId}", roleId);
                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy quyền có thể thêm: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> AssignRoleToUserAsync(int adminUserId, int userId, int roleId)
        {
            try
            {
                _logger.LogInformation("Admin {AdminId} attempting to assign role {RoleId} to user {UserId}",
                    adminUserId, roleId, userId);

                // 1. Kiểm tra user
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User không tồn tại."
                    };
                }

                // 2. Kiểm tra role
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null || role.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // 3. Kiểm tra quyền quản lý (nếu là custom role)
                if (role.IsCustom)
                {
                    var organizationRole = await _unitOfWork.OrganizationRoleRepository.GetQuery()
                        .FirstOrDefaultAsync(or => or.RoleId == roleId && !or.IsDeleted);

                    if (organizationRole != null)
                    {
                        var canManage = await CanManageRoleAsync(adminUserId, organizationRole.OrganizationId);
                        if (!canManage.IsSuccess || !canManage.Data)
                        {
                            return new Result<bool>
                            {
                                IsSuccess = false,
                                Error = "Bạn không có quyền gán role này."
                            };
                        }

                        // Kiểm tra user có thuộc cùng organization không
                        if (user.OrganizationId != organizationRole.OrganizationId)
                        {
                            return new Result<bool>
                            {
                                IsSuccess = false,
                                Error = "Chỉ có thể gán role cho user trong cùng tổ chức."
                            };
                        }
                    }
                }

                // 4. Cập nhật role cho user
                user.RoleId = roleId;
                user.ModifiedDate = DateTimeOffset.UtcNow;
                user.ModifiedBy = adminUserId;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // 5. Gửi thông báo
                await _notificationService.CreateNotificationAsync(
                    userId,
                    "RoleAssigned",
                    $"Bạn đã được gán role '{role.DisplayName ?? role.Name}'.",
                    adminUserId,
                    roleId,
                    "Role",
                    "/profile"
                );

                _logger.LogInformation("Admin {AdminId} successfully assigned role {RoleId} to user {UserId}",
                    adminUserId, roleId, userId);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning role to user");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi gán role cho user: {ex.Message}"
                };
            }
        }
        public async Task<Result<List<UserRoleViewModel>>> GetUsersByRoleAndOrganizationAsync(int roleId, int organizationId)
        {
            try
            {
                var usersQuery = _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Role)
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Where(u => u.RoleId == roleId &&
                               u.OrganizationId == organizationId &&
                               !u.IsDeleted);

                // Thực hiện Select để tạo ViewModel
                var users = await usersQuery.Select(u => new UserRoleViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    FullName = $"{u.FirstName} {u.LastName}", // FullName được tạo ở đây
                    Email = u.Email,
                    Avatar = u.Avatar,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    RoleDisplayName = u.Role.DisplayName,
                    OrganizationId = u.OrganizationId,
                    OrganizationName = u.Organization.Name,
                    DepartmentId = u.DeptId,
                    DepartmentName = u.Department.Name,
                    IsActive = u.Status == 1, // Giả định Status = 1 là active
                    CreatedDate = u.CreatedDate
                })
                .ToListAsync(); // Tải dữ liệu vào bộ nhớ trước khi sắp xếp

                // Sắp xếp dữ liệu sau khi đã được tải vào bộ nhớ
                var sortedUsers = users.OrderBy(u => u.FullName).ToList();

                return new Result<List<UserRoleViewModel>>
                {
                    IsSuccess = true,
                    Data = sortedUsers
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by role {RoleId} and organization {OrgId}", roleId, organizationId);
                return new Result<List<UserRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách user: {ex.Message}"
                };
            }
        }


        public async Task<Result<List<UserRoleViewModel>>> GetUsersByOrganizationAsync(int organizationId)
        {
            try
            {
                var usersQuery = _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Role)
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted);

                // Thực hiện Select để tạo ViewModel và tải dữ liệu vào bộ nhớ
                var users = await usersQuery.Select(u => new UserRoleViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    FullName = $"{u.FirstName} {u.LastName}", // FullName được tạo ở đây
                    Email = u.Email,
                    Avatar = u.Avatar,
                    RoleId = u.RoleId,
                    RoleName = u.Role != null ? u.Role.Name : null,
                    RoleDisplayName = u.Role != null ? u.Role.DisplayName : null,
                    OrganizationId = u.OrganizationId,
                    OrganizationName = u.Organization.Name,
                    DepartmentId = u.DeptId,
                    DepartmentName = u.Department != null ? u.Department.Name : null,
                    IsActive = u.Status == 1,
                    CreatedDate = u.CreatedDate
                })
                .ToListAsync(); // Tải dữ liệu vào bộ nhớ

                // Sắp xếp dữ liệu sau khi đã được tải vào bộ nhớ
                var sortedUsers = users.OrderBy(u => u.FullName).ToList();

                return new Result<List<UserRoleViewModel>>
                {
                    IsSuccess = true,
                    Data = sortedUsers
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by organization {OrgId}", organizationId);
                return new Result<List<UserRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách user: {ex.Message}"
                };
            }
        }


        public async Task<Result<List<PermissionViewModel>>> GetAllPermissionsAsync()
        {
            try
            {
                var permissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => !p.IsDeleted)
                    .Select(p => new PermissionViewModel
                    {
                        Id = p.Id,
                        Code = p.Code,
                        Name = p.DisplayName,
                        Description = p.Description
                    })
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = true,
                    Data = permissions
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all permissions");
                return new Result<List<PermissionViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách permission: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> CanManageRoleAsync(int adminUserId, int organizationId)
        {
            try
            {
                var adminUser = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == adminUserId && !u.IsDeleted);

                if (adminUser == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User không tồn tại."
                    };
                }

                // Kiểm tra role có quyền quản lý không
                if (!IsOrganizationAdminRole(adminUser.Role?.Name))
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền quản lý role."
                    };
                }

                // Kiểm tra có thuộc cùng organization không
                if (adminUser.OrganizationId != organizationId)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn chỉ có thể quản lý role trong tổ chức của mình."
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
                _logger.LogError(ex, "Error checking role management permission");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi kiểm tra quyền: {ex.Message}"
                };
            }
        }




        #region Private Helper Methods

        private async Task UpdateRolePermissionsInternalAsync(int roleId, List<int> permissionIds, int adminUserId)
        {
            // Đảm bảo permissionIds không null để tránh NullReferenceException
            var requestedPermissionIds = permissionIds?.ToHashSet() ?? new HashSet<int>();

            // Lấy TẤT CẢ các bản ghi role_permission hiện có cho role này, bao gồm cả đã xóa mềm,
            // để quản lý chúng một cách chính xác (xóa cứng, kích hoạt lại, thêm mới).
            var allExistingRolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
     .Where(rp => rp.RoleId == roleId) // Lọc theo RoleId ở đây
     .ToListAsync();

            // 1. Xác định các quyền hiện đang active nhưng không có trong yêu cầu mới -> XÓA CỨNG chúng
            var permissionsToHardDelete = allExistingRolePermissions
                .Where(rp => !rp.IsDeleted && !requestedPermissionIds.Contains(rp.PermissionId))
                .ToList();

            foreach (var rp in permissionsToHardDelete)
            {
                _unitOfWork.RolePermissionRepository.Delete(rp); // Thực hiện xóa cứng khỏi database
                _logger.LogInformation("Hard deleting RolePermission: RoleId={RoleId}, PermissionId={PermissionId}", rp.RoleId, rp.PermissionId);
            }

            // 2. Xác định các quyền đã bị xóa mềm nhưng bây giờ có trong yêu cầu mới -> KÍCH HOẠT LẠI chúng
            var permissionsToReactivate = allExistingRolePermissions
                .Where(rp => rp.IsDeleted && requestedPermissionIds.Contains(rp.PermissionId))
                .ToList();

            foreach (var rp in permissionsToReactivate)
            {
                rp.IsDeleted = false;
                rp.DeleteAt = null; // Xóa thời gian xóa mềm
                rp.ModifiedDate = DateTimeOffset.UtcNow;
                rp.ModifiedBy = adminUserId;
                _unitOfWork.RolePermissionRepository.Update(rp); // Đánh dấu để cập nhật
                _logger.LogInformation("Reactivating RolePermission: RoleId={RoleId}, PermissionId={PermissionId}", rp.RoleId, rp.PermissionId);
            }

            // 3. Xác định các quyền có trong yêu cầu mới nhưng chưa tồn tại (chưa active và chưa bị xóa mềm) -> THÊM MỚI chúng
            var existingPermissionIds = allExistingRolePermissions.Select(rp => rp.PermissionId).ToHashSet();
            var permissionsToAdd = requestedPermissionIds
                .Where(pId => !existingPermissionIds.Contains(pId))
                .ToList();

            if (permissionsToAdd.Any())
            {
                var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning("Role {RoleId} not found when updating permissions.", roleId);
                    return;
                }

                // Lấy thông tin chi tiết của các permission hợp lệ từ DB
                var validPermissions = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => permissionsToAdd.Contains(p.Id) && !p.IsDeleted)
                    .ToListAsync();

                foreach (var permission in validPermissions)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permission.Id,
                        RoleName = role.Name, // Đảm bảo trường này được điền đúng
                        PermissionName = permission.Code, // Đảm bảo trường này được điền đúng
                        CreatedDate = DateTimeOffset.UtcNow,
                        ModifiedDate = DateTimeOffset.UtcNow,
                        CreatedBy = adminUserId,
                        ModifiedBy = adminUserId,
                        IsDeleted = false
                    };
                    _unitOfWork.RolePermissionRepository.Add(rolePermission); // Đánh dấu để thêm mới
                    _logger.LogInformation("Adding new RolePermission: RoleId={RoleId}, PermissionId={PermissionId}", rolePermission.RoleId, rolePermission.PermissionId);
                }
            }
            // Việc gọi SaveChangesAsync() sẽ được thực hiện ở phương thức gọi (ví dụ: UpdateCustomRoleAsync)
        }

        private bool IsOrganizationAdminRole(string roleName)
        {
            return !string.IsNullOrEmpty(roleName) && _organizationAdminRoles.Contains(roleName);
        }

        #endregion
    }



}
