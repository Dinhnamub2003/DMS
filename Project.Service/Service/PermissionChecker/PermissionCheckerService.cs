using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.PermissionChecker
{
    public class PermissionCheckerService(IUnitOfWork unitOfWork) : IPermissionCheckerService
    {
        public async Task<bool> HasPermissionAsync(int userId, string permissionCode)
        {
            try
            {
                var userRoles = await unitOfWork.AppUserRepository
                .GetQuery()
                .Where(ur => ur.Id == userId)
                .Select(ur => ur.RoleId)
                .ToListAsync();

                var roleHasPermission = await unitOfWork.RolePermissionRepository
                    .GetQuery()
                    .AnyAsync(rp => userRoles.Contains(rp.RoleId) && rp.PermissionName == permissionCode);

                if (roleHasPermission)
                    return true;

                // 2. Kiểm tra quyền theo UserPermission
                var userPermissions = await unitOfWork.UserPermissionRepository
                    .GetQuery()
                    .Include(up => up.Permission)
                    .Where(up => up.UserId == userId
                                 && up.Permission.Code == permissionCode
                                 && !up.IsExpired
                                 && (up.IsForever || (DateTime.Now >= up.FromDatetime && (up.ToDatetime == null || DateTime.Now <= up.ToDatetime))))
                    .AnyAsync();

                return userPermissions;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occurred while checking permissions: {ex.Message}");
                return false;
            }

            
        }
    }
}
