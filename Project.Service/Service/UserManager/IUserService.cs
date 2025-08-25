using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Project.Data.Exceptions;
using Project.Model.Model.FilterModel;
using Project.Model.Model.UserModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.UserManager
{
    public interface IUserService
    {
        Task<Result<UserViewModel>> GetCurentUserByIdAsync(int userId);
        Task<Result<UserViewModel>> GetUserById(int userId);
        Task<Result<PaginatedList<UserViewModel>>> GetAllUsersAsync(int pageIndex, int pageSize);
        Task<Result<UserViewModel>> GetUserProfileAsync(int userId);
        Task<Result<bool>> UpdateProfileAsync(int userId, UserProfileUpdateModel profileModel);
        Task<Result<bool>> UpdateAvatarAsync(int userId, IFormFile avatarFile);
        Task<Result<bool>> DeleteUserAsync(int userId);
        Task<Result<bool>> RestoreUserAsync(int userId);
        Task<Result<List<UserViewModel>>> GetUsersByOrganizationAsync(int organizationId);
        Task<Result<List<UserViewModel>>> GetUsersByDepartmentAsync(int departmentId);
        Task<Result<List<UserViewModel>>> GetUsersByRoleAsync(int roleId);
        Task<Result<bool>> ChangeUserStatusAsync(int userId, int status);
        Task<Result<bool>> AssignRoleAsync(int userId, int roleId);
        Task<Result<bool>> AssignOrganizationAsync(int userId, int organizationId);
        Task<Result<bool>> AssignDepartmentAsync(int userId, int departmentId);
        Task<Result<PaginatedList<UserViewModel>>> FilterUserSendFeedback(UserFeedbackFilterModel userFilterModel);
        Task<Result<PaginatedList<UserViewModel>>> GetAllUsersForSendFeedbackAsync(int pageIndex, int pageSize);
        Task<Result<List<UserViewModel>>> GetUserByListUserId(List<int> userId, int organizationId);

        // User Management CRUD methods
        Task<Result<PaginatedList<UserManageModel>>> GetUsersManagementAsync(int pageIndex, int pageSize, string? keyword = null, int? organizationId = null, int? departmentId = null, int? roleId = null);
        Task<Result<UserManageModel>> GetUserManagementByIdAsync(int id);
        Task<Result<UserManageModel>> CreateUserAsync(UserAddModel model, int createdBy);
        Task<Result<UserManageModel>> CreateAdminAsync(AdminCreateModel model, int createdBy);
        Task<Result<UserManageModel>> UpdateUserAsync(UserUpdateModel model, int modifiedBy);
        Task<Result<bool>> SoftDeleteUserAsync(int id, int deletedBy);
        Task<Result<bool>> RestoreUserManagementAsync(int id, int restoredBy);
        Task<Result<bool>> CanDeleteUserAsync(int id); // Check if user can be deleted

    }
}
