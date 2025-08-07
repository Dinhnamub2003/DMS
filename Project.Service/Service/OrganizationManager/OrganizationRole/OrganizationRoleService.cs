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

                // 2. Kiểm tra tên role đã tồn tại chưa (trong cùng organization hoặc system roles)
                var existingRole = await _unitOfWork.AppRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(r => r.Name == request.Name &&
                                            (r.OrganizationId == request.OrganizationId || r.OrganizationId == null) &&
                                            !r.IsDeleted);

                if (existingRole != null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"Role với tên '{request.Name}' đã tồn tại trong tổ chức này hoặc là role hệ thống."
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

                // 4. Tạo role mới với OrganizationId
                var newRole = new AppRole
                {
                    Name = request.Name,
                    DisplayName = request.DisplayName ?? request.Name,
                    Description = request.Description,
                    IsCustom = true,
                    OrganizationId = request.OrganizationId, // Gán trực tiếp OrganizationId
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = adminUserId,
                    ModifiedBy = adminUserId,
                    IsDeleted = false
                };

                _unitOfWork.AppRoleRepository.Add(newRole);
                await _unitOfWork.SaveChangesAsync();

                // 5. Thêm permissions nếu có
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

                // 2. Kiểm tra quyền (role phải có OrganizationId)
                if (!role.OrganizationId.HasValue)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không thuộc về tổ chức nào."
                    };
                }

                var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                if (!canManage.IsSuccess || !canManage.Data)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền chỉnh sửa role này."
                    };
                }

                // 3. Cập nhật thông tin role
                if (!string.IsNullOrEmpty(request.DisplayName))
                    role.DisplayName = request.DisplayName;

                if (!string.IsNullOrEmpty(request.Description))
                    role.Description = request.Description;

                role.ModifiedDate = DateTimeOffset.UtcNow;
                role.ModifiedBy = adminUserId;

                _unitOfWork.AppRoleRepository.Update(role);

                // 4. Cập nhật permissions nếu có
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

                // 2. Kiểm tra quyền (role phải có OrganizationId)
                if (!role.OrganizationId.HasValue)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Role không thuộc về tổ chức nào."
                    };
                }

                var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                if (!canManage.IsSuccess || !canManage.Data)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Bạn không có quyền xóa role này."
                    };
                }

                // 3. Kiểm tra có user nào đang sử dụng role này không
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

                // 4. Soft delete role
                role.IsDeleted = true;
                role.DeleteAt = DateTimeOffset.UtcNow;
                role.ModifiedDate = DateTimeOffset.UtcNow;
                role.ModifiedBy = adminUserId;

                // 5. Soft delete role permissions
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
                // Lấy role với thông tin organization
                var role = await _unitOfWork.AppRoleRepository.GetQuery()
                    .Include(r => r.Organization)
                    .FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted);

                if (role == null)
                {
                    return new Result<CustomRoleViewModel>
                    {
                        IsSuccess = false,
                        Error = "Role không tồn tại."
                    };
                }

                // Lấy permissions của role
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
                    OrganizationId = role.OrganizationId ?? 0,
                    OrganizationName = role.Organization?.Name ?? "System Role",
                    UserCount = userCount,
                    PermissionCount = rolePermissions.Count,
                    CreatedDate = role.CreatedDate,
                    CreatedByName = createdByUser != null ? $"{createdByUser.FirstName} {createdByUser.LastName}" : "N/A",
                    Permissions = rolePermissions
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
                // Lấy tất cả roles thuộc organization này (bao gồm system roles được sử dụng)
                var organizationRoles = await _unitOfWork.AppRoleRepository.GetQuery()
                    .Include(r => r.Organization)
                    .Where(r => r.OrganizationId == organizationId && !r.IsDeleted)
                    .ToListAsync();

                // Lấy các system roles đang được sử dụng bởi users trong organization
                var systemRolesInUse = await _unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted && u.RoleId.HasValue)
                    .Join(_unitOfWork.AppRoleRepository.GetQuery().Where(r => r.OrganizationId == null && !r.IsDeleted),
                          u => u.RoleId,
                          r => r.Id,
                          (u, r) => r)
                    .Distinct()
                    .ToListAsync();

                var allRoles = organizationRoles.Concat(systemRolesInUse).ToList();
                var viewModels = new List<CustomRoleViewModel>();

                foreach (var role in allRoles)
                {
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

                    var organization = await _unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);

                    var viewModel = new CustomRoleViewModel
                    {
                        Id = role.Id,
                        Name = role.Name,
                        DisplayName = role.DisplayName,
                        Description = role.Description,
                        IsCustom = role.IsCustom,
                        OrganizationId = role.OrganizationId ?? organizationId,
                        OrganizationName = role.Organization?.Name ?? organization?.Name ?? "System Role",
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
                // Chỉ lấy các custom roles thuộc organization này
                var customRoles = await _unitOfWork.AppRoleRepository.GetQuery()
                    .Include(r => r.Organization)
                    .Where(r => r.OrganizationId == organizationId && r.IsCustom && !r.IsDeleted)
                    .ToListAsync();

                var viewModels = new List<CustomRoleViewModel>();

                foreach (var role in customRoles)
                {
                    var createdByUser = await _unitOfWork.AppUserRepository.GetByIdAsync(role.CreatedBy);
                    var userCount = await _unitOfWork.AppUserRepository.GetQuery()
                        .CountAsync(u => u.RoleId == role.Id && !u.IsDeleted);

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

                    var viewModel = new CustomRoleViewModel
                    {
                        Id = role.Id,
                        Name = role.Name,
                        DisplayName = role.DisplayName,
                        Description = role.Description,
                        IsCustom = role.IsCustom,
                        OrganizationId = role.OrganizationId ?? 0,
                        OrganizationName = role.Organization?.Name ?? "N/A",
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
                _logger.LogError(ex, "Error getting custom roles by organization {OrgId}", organizationId);
                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách role tùy chỉnh: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<CustomRoleViewModel>>> GetSystemRolesAsync()
        {
            try
            {
                // Lấy tất cả system roles (OrganizationId = null)
                var systemRoles = await _unitOfWork.AppRoleRepository.GetQuery()
                    .Where(r => r.OrganizationId == null && !r.IsDeleted)
                    .ToListAsync();

                var viewModels = new List<CustomRoleViewModel>();

                foreach (var role in systemRoles)
                {
                    var createdByUser = await _unitOfWork.AppUserRepository.GetByIdAsync(role.CreatedBy);
                    var userCount = await _unitOfWork.AppUserRepository.GetQuery()
                        .CountAsync(u => u.RoleId == role.Id && !u.IsDeleted);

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

                    var viewModel = new CustomRoleViewModel
                    {
                        Id = role.Id,
                        Name = role.Name,
                        DisplayName = role.DisplayName,
                        Description = role.Description,
                        IsCustom = role.IsCustom,
                        OrganizationId = 0, // System role không thuộc organization nào
                        OrganizationName = "System Role",
                        UserCount = userCount,
                        PermissionCount = rolePermissions.Count,
                        CreatedDate = role.CreatedDate,
                        CreatedByName = createdByUser != null ? $"{createdByUser.FirstName} {createdByUser.LastName}" : "System",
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
                _logger.LogError(ex, "Error getting system roles");
                return new Result<List<CustomRoleViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Lỗi khi lấy danh sách role hệ thống: {ex.Message}"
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

                // 2. Kiểm tra quyền quản lý (chỉ với custom roles)
                if (role.IsCustom && role.OrganizationId.HasValue)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }
                else if (!role.IsCustom)
                {
                    // Kiểm tra quyền admin hệ thống cho system roles
                    var adminUser = await _unitOfWork.AppUserRepository.GetQuery()
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Id == adminUserId && !u.IsDeleted);

                    if (adminUser?.Role?.Name != "SuperAdmin")
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Chỉ SuperAdmin mới có thể chỉnh sửa system roles."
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
                if (role.IsCustom && role.OrganizationId.HasValue)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }
                else if (!role.IsCustom)
                {
                    var adminUser = await _unitOfWork.AppUserRepository.GetQuery()
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Id == adminUserId && !u.IsDeleted);

                    if (adminUser?.Role?.Name != "SuperAdmin")
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Chỉ SuperAdmin mới có thể chỉnh sửa system roles."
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
                if (role.IsCustom && role.OrganizationId.HasValue)
                {
                    var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền quản lý role này."
                        };
                    }
                }
                else if (!role.IsCustom)
                {
                    var adminUser = await _unitOfWork.AppUserRepository.GetQuery()
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Id == adminUserId && !u.IsDeleted);

                    if (adminUser?.Role?.Name != "SuperAdmin")
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Chỉ SuperAdmin mới có thể chỉnh sửa system roles."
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

                // 3. Kiểm tra quyền gán role
                if (role.IsCustom && role.OrganizationId.HasValue)
                {
                    // Custom role: kiểm tra quyền quản lý organization
                    var canManage = await CanManageRoleAsync(adminUserId, role.OrganizationId.Value);
                    if (!canManage.IsSuccess || !canManage.Data)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền gán role này."
                        };
                    }

                    // Kiểm tra user có thuộc cùng organization không
                    if (user.OrganizationId != role.OrganizationId)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Chỉ có thể gán role cho user trong cùng tổ chức."
                        };
                    }
                }
                else
                {
                    // System role: kiểm tra quyền admin hệ thống hoặc organization admin
                    var adminUser = await _unitOfWork.AppUserRepository.GetQuery()
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Id == adminUserId && !u.IsDeleted);

                    bool canAssignSystemRole = adminUser?.Role?.Name == "SuperAdmin" ||
                                             (user.OrganizationId.HasValue &&
                                              IsOrganizationAdminRole(adminUser?.Role?.Name) &&
                                              adminUser?.OrganizationId == user.OrganizationId);

                    if (!canAssignSystemRole)
                    {
                        return new Result<bool>
                        {
                            IsSuccess = false,
                            Error = "Bạn không có quyền gán system role này."
                        };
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
                // Tải dữ liệu vào bộ nhớ trước khi sắp xếp theo FullName được tính toán
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Role)
                    .Include(u => u.Organization)
                    .Include(u => u.Department) // Thêm include cho Department
                    .Where(u => u.RoleId == roleId && u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => new UserRoleViewModel
                    {
                        UserId = u.Id,
                        UserName = u.UserName, // Thêm UserName
                        FullName = $"{u.FirstName} {u.LastName}",
                        Email = u.Email,
                        Avatar = u.Avatar, // Thêm Avatar
                        RoleId = u.RoleId,
                        RoleName = u.Role != null ? u.Role.DisplayName ?? u.Role.Name : null, // null thay vì "N/A" nếu muốn
                        RoleDisplayName = u.Role != null ? u.Role.DisplayName : null,
                        OrganizationId = u.OrganizationId,
                        OrganizationName = u.Organization != null ? u.Organization.Name : null,
                        DepartmentId = u.DeptId, // Lấy DeptId
                        DepartmentName = u.Department != null ? u.Department.Name : null, // Lấy DepartmentName
                        IsActive = u.Status == 1, // Giả định Status = 1 là active
                        CreatedDate = u.CreatedDate // Thêm CreatedDate
                    })
                    .ToListAsync(); // Tải dữ liệu vào bộ nhớ

                // Sắp xếp dữ liệu trong bộ nhớ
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
                // Tải dữ liệu vào bộ nhớ trước khi sắp xếp theo FullName được tính toán
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Role)
                    .Include(u => u.Organization)
                    .Include(u => u.Department) // Thêm include cho Department
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .Select(u => new UserRoleViewModel
                    {
                        UserId = u.Id,
                        UserName = u.UserName,
                        FullName = $"{u.FirstName} {u.LastName}",
                        Email = u.Email,
                        Avatar = u.Avatar,
                        RoleId = u.RoleId,
                        RoleName = u.Role != null ? u.Role.DisplayName ?? u.Role.Name : null,
                        RoleDisplayName = u.Role != null ? u.Role.DisplayName : null,
                        OrganizationId = u.OrganizationId,
                        OrganizationName = u.Organization != null ? u.Organization.Name : null,
                        DepartmentId = u.DeptId, // Lấy DeptId
                        DepartmentName = u.Department != null ? u.Department.Name : null, // Lấy DepartmentName
                        IsActive = u.Status == 1,
                        CreatedDate = u.CreatedDate
                    })
                    .ToListAsync(); // Tải dữ liệu vào bộ nhớ

                // Sắp xếp dữ liệu trong bộ nhớ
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
                    Error = $"Lỗi khi lấy danh sách user trong tổ chức: {ex.Message}"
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
                    Error = $"Lỗi khi lấy danh sách quyền: {ex.Message}"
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
                        Error = "Admin user không tồn tại."
                    };
                }

                // SuperAdmin có thể quản lý tất cả
                if (adminUser.Role?.Name == "SuperAdmin")
                {
                    return new Result<bool>
                    {
                        IsSuccess = true,
                        Data = true
                    };
                }

                // Kiểm tra admin thuộc cùng organization và có role admin
                bool canManage = adminUser.OrganizationId == organizationId &&
                               IsOrganizationAdminRole(adminUser.Role?.Name);

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = canManage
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

        // Helper methods
        private bool IsOrganizationAdminRole(string roleName)
        {
            return _organizationAdminRoles.Contains(roleName);
        }

        private async Task UpdateRolePermissionsInternalAsync(int roleId, List<int> permissionIds, int adminUserId)
        {
            // 1. Lấy role để có thông tin
            var role = await _unitOfWork.AppRoleRepository.GetByIdAsync(roleId);
            if (role == null) return;

            // Lấy tất cả các RolePermission hiện tại cho role này (bao gồm cả đã xóa mềm)
            var currentRolePermissions = await _unitOfWork.RolePermissionRepository.GetQuery()
                .Where(rp => rp.RoleId == roleId)
                .ToListAsync();

            // Tạo HashSet để tra cứu nhanh các permissionId mới
            var newPermissionIds = new HashSet<int>(permissionIds ?? new List<int>());

            var permissionsToUpdate = new List<RolePermission>();
            var permissionsToAdd = new List<RolePermission>();

            // Xử lý các permissions hiện có
            foreach (var rp in currentRolePermissions)
            {
                if (newPermissionIds.Contains(rp.PermissionId))
                {
                    // Permission này có trong danh sách mới
                    if (rp.IsDeleted)
                    {
                        // Kích hoạt lại nếu đang bị xóa mềm
                        rp.IsDeleted = false;
                        rp.DeleteAt = null; // Xóa thời gian xóa mềm
                        rp.ModifiedDate = DateTimeOffset.UtcNow;
                        rp.ModifiedBy = adminUserId;
                        permissionsToUpdate.Add(rp);
                    }
                    // Nếu không bị xóa mềm, không cần làm gì (đã ở trạng thái đúng)

                    // Loại bỏ khỏi newPermissionIds để chỉ còn lại các permission cần thêm mới hoàn toàn
                    newPermissionIds.Remove(rp.PermissionId);
                }
                else
                {
                    // Permission này không có trong danh sách mới
                    if (!rp.IsDeleted)
                    {
                        // Xóa mềm nếu đang hoạt động
                        rp.IsDeleted = true;
                        rp.DeleteAt = DateTimeOffset.UtcNow;
                        rp.ModifiedDate = DateTimeOffset.UtcNow;
                        rp.ModifiedBy = adminUserId;
                        permissionsToUpdate.Add(rp);
                    }
                    // Nếu đã bị xóa mềm, không cần làm gì (đã ở trạng thái đúng)
                }
            }

            // Thêm các permissions còn lại trong newPermissionIds (những cái chưa từng tồn tại hoặc không được xử lý ở trên)
            if (newPermissionIds.Any())
            {
                var validPermissionsToAdd = await _unitOfWork.PermissionRepository.GetQuery()
                    .Where(p => newPermissionIds.Contains(p.Id) && !p.IsDeleted)
                    .ToListAsync();

                foreach (var permission in validPermissionsToAdd)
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
                    permissionsToAdd.Add(rolePermission);
                }
            }

            // Thực hiện các thao tác thêm và cập nhật
            if (permissionsToUpdate.Any())
            {
                _unitOfWork.RolePermissionRepository.UpdateRange(permissionsToUpdate);
            }
            if (permissionsToAdd.Any())
            {
                _unitOfWork.RolePermissionRepository.AddRange(permissionsToAdd);
            }
            // SaveChangesAsync sẽ được gọi ở hàm gọi bên ngoài (UpdateCustomRoleAsync hoặc UpdateRolePermissionsAsync)
        }
    
}
}