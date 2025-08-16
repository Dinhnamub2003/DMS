// Project.Service.Service.OrganizationRoles/IOrganizationRoleService.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationRole;
using Project.Model.Model.UserModel.PermissionModel;
using Project.Shared.Common;

namespace Project.Service.Service.OrganizationRoles
{
    public interface IOrganizationRoleService
    {
        // Role Management
        Task<Result<bool>> CreateCustomRoleAsync(int adminUserId, CreateCustomRoleRequest request);
        Task<Result<bool>> UpdateCustomRoleAsync(int adminUserId, int roleId, UpdateCustomRoleRequest request);
        Task<Result<bool>> DeleteCustomRoleAsync(int adminUserId, int roleId);
        Task<Result<CustomRoleViewModel>> GetCustomRoleByIdAsync(int roleId);
        Task<Result<List<CustomRoleViewModel>>> GetCustomRolesByOrganizationAsync(int organizationId);

        // Role Permission Management
        Task<Result<bool>> AddPermissionsToRoleAsync(int adminUserId, int roleId, List<int> permissionIds);
        Task<Result<bool>> RemovePermissionsFromRoleAsync(int adminUserId, int roleId, List<int> permissionIds);
        Task<Result<bool>> UpdateRolePermissionsAsync(int adminUserId, int roleId, List<int> permissionIds);
        Task<Result<List<PermissionViewModel>>> GetRolePermissionsAsync(int roleId);
        Task<Result<List<PermissionViewModel>>> GetAvailablePermissionsForRoleAsync(int roleId);

        // User Role Management
        Task<Result<bool>> AssignRoleToUserAsync(int adminUserId, int userId, int roleId);
        //Task<Result<List<UserRoleViewModel>>> GetUsersByRoleAndOrganizationAsync(int roleId, int organizationId);

        Task<Result<List<UserRoleViewModel>>> GetUsersByRoleAndOrganizationAsync(string name, int organizationId);
        Task<Result<List<UserRoleViewModel>>> GetUsersByOrganizationAsync(
            int organizationId,
            bool includeCurrentUser, // Tham số mới
            int currentUserId,       // Tham số mới
            string searchTerm = null);// Tham số mới

        // Permission queries
        Task<Result<List<PermissionViewModel>>> GetAllPermissionsAsync();
        Task<Result<bool>> CanManageRoleAsync(int adminUserId, int organizationId);
    }
}