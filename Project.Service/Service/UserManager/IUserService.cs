using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Project.Data.Exceptions;
using Project.Model.Model.UserModel;
using Project.Shared.Common;

namespace Project.Service.Service.UserManager
{
    public interface IUserService
    {



        Task<Result<UserViewModel>> GetUserByIdAsync(int userId);
        Task<Result<List<UserViewModel>>> GetAllUsersAsync();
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
       
        

    }
}
