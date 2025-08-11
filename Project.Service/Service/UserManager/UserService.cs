using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using Google.Apis.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Exceptions;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Model.Model.UserModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.Service.Service.UserManager
{

    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly CloudinaryService _cloudinaryService;
        private readonly UserProfileUpdateModelValidator _userProfileValidator;

        private readonly IDistributedCache _cache; // Thêm IDistributedCache
        private readonly ILogger<UserService> _logger; // Thêm logging (khuyến nghị)


        public UserService(
          IUnitOfWork unitOfWork,
          IMapper mapper,
          UserManager<AppUser> userManager,
          CloudinaryService cloudinaryService,
          UserProfileUpdateModelValidator userProfileValidator,
          IDistributedCache cache,
          ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _cloudinaryService = cloudinaryService;
            _userProfileValidator = userProfileValidator;
            _cache = cache;
            _logger = logger;
        }


        public async Task<Result<UserViewModel>> GetCurentUserByIdAsync(int userId)
        {
            try
            {

                // Nếu không có trong cache, truy vấn từ database
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

                if (user == null)
                {
                    return new Result<UserViewModel>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                var userViewModel = _mapper.Map<UserViewModel>(user);



                string serializedData = JsonSerializer.Serialize(userViewModel);


                return new Result<UserViewModel>
                {
                    IsSuccess = true,
                    Data = userViewModel
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user with ID: {UserId}", userId);
                return new Result<UserViewModel>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving user: {ex.Message}"
                };
            }
        }

        // Thêm phương thức để xóa cache khi user được cập nhật
        private async Task InvalidateUserCache(int userId)
        {
            string cacheKey = $"User:{userId}";
            await _cache.RemoveAsync(cacheKey);
        }
        public async Task<Result<PaginatedList<UserViewModel>>> GetAllUsersAsync(int pageIndex, int pageSize)
        {
            try
            {
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => !u.IsDeleted)
                    .OrderBy(u => u.FirstName)
                    .ThenBy(u => u.LastName)
                    .OrderByDescending(u => u.CreatedDate)
                    .ToListAsync();

                var pageEntities = await PaginatedList<AppUser>.CreateAsync(
                   users.AsQueryable(),
                   pageIndex,
                   pageSize
               );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result< PaginatedList<UserViewModel>>.Failure("User not found");
                }
                var pageViewModels = new PaginatedList<UserViewModel>(
                    _mapper.Map<List<UserViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );
                return Result<PaginatedList<UserViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return new Result<PaginatedList<UserViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving users: {ex.Message}"
                };
            }
        }

        public async Task<Result<UserViewModel>> GetUserProfileAsync(int userId)
        {
            return await GetCurentUserByIdAsync(userId);
        }

        public async Task<Result<bool>> UpdateProfileAsync(int userId, UserProfileUpdateModel profileModel)
        {
            try
            {
                // Validate input model
                var validationResult = await _userProfileValidator.ValidateAsync(profileModel);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = string.Join("; ", errors)
                    };
                }

                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                // Check if email is already taken by another user
                var existingUser = await _userManager.FindByEmailAsync(profileModel.Email);
                if (existingUser != null && existingUser.Id != userId)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Email đã được sử dụng bởi người dùng khác."
                    };
                }

                // Map profile data to user
                _mapper.Map(profileModel, user);
                user.ModifiedDate = DateTimeOffset.UtcNow;
                user.ModifiedBy = userId;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error updating profile: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> UpdateAvatarAsync(int userId, IFormFile avatarFile)
        {
            try
            {
                if (avatarFile == null || avatarFile.Length == 0)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Avatar file is required."
                    };
                }

                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(avatarFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Only image files (jpg, jpeg, png, gif) are allowed."
                    };
                }

                // Validate file size (5MB max)
                if (avatarFile.Length > 5 * 1024 * 1024)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "File size cannot exceed 5MB."
                    };
                }

                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                // Upload to Cloudinary
                var avatarUrl = _cloudinaryService.UploadMediaFile(avatarFile);
                if (string.IsNullOrEmpty(avatarUrl))
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Failed to upload avatar to cloud storage."
                    };
                }

                // Update user avatar
                user.Avatar = avatarUrl;
                user.ModifiedDate = DateTimeOffset.UtcNow;
                user.ModifiedBy = userId;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error updating avatar: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                // Soft delete
                user.IsDeleted = true;
                user.DeleteAt = DateTimeOffset.UtcNow;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error deleting user: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> RestoreUserAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                if (!user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User is not deleted."
                    };
                }

                // Restore user
                user.Undo();
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error restoring user: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserViewModel>>> GetUsersByOrganizationAsync(int organizationId)
        {
            try
            {
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                    .OrderBy(u => u.FirstName)
                    .ThenBy(u => u.LastName)
                    .ToListAsync();

                var userViewModels = _mapper.Map<List<UserViewModel>>(users);
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = true,
                    Data = userViewModels
                };
            }
            catch (Exception ex)
            {
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving users by organization: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserViewModel>>> GetUsersByDepartmentAsync(int departmentId)
        {
            try
            {
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => u.DeptId == departmentId && !u.IsDeleted)
                    .OrderBy(u => u.FirstName)
                    .ThenBy(u => u.LastName)
                    .ToListAsync();

                var userViewModels = _mapper.Map<List<UserViewModel>>(users);
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = true,
                    Data = userViewModels
                };
            }
            catch (Exception ex)
            {
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving users by department: {ex.Message}"
                };
            }
        }

        public async Task<Result<List<UserViewModel>>> GetUsersByRoleAsync(int roleId)
        {
            try
            {
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => u.RoleId == roleId && !u.IsDeleted)
                    .OrderBy(u => u.FirstName)
                    .ThenBy(u => u.LastName)
                    .ToListAsync();

                var userViewModels = _mapper.Map<List<UserViewModel>>(users);
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = true,
                    Data = userViewModels
                };
            }
            catch (Exception ex)
            {
                return new Result<List<UserViewModel>>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving users by role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> ChangeUserStatusAsync(int userId, int status)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                user.Status = status;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error changing user status: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> AssignRoleAsync(int userId, int roleId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                // Verify role exists (assuming you have RoleRepository)
                // var role = await _unitOfWork.RoleRepository.GetByIdAsync(roleId);
                // if (role == null)
                // {
                //     return new Result<bool>
                //     {
                //         IsSuccess = false,
                //         Error = $"Role with ID {roleId} not found."
                //     };
                // }

                user.RoleId = roleId;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error assigning role: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> AssignOrganizationAsync(int userId, int organizationId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                user.OrganizationId = organizationId;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error assigning organization: {ex.Message}"
                };
            }
        }

        public async Task<Result<bool>> AssignDepartmentAsync(int userId, int departmentId)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                user.DeptId = departmentId;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = $"Error assigning department: {ex.Message}"
                };
            }
        }

        public async Task<Result<PaginatedList<UserViewModel>>> FilterUserSendFeedback(UserFeedbackFilterModel userFilterModel)
        {
            try
            {
                var query = _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Department).AsQueryable();

                var filterKeyword = userFilterModel.Keyword?.Trim();

                if (!string.IsNullOrWhiteSpace(filterKeyword))
                    query = query.Where(u => (u.FirstName + " " + u.LastName).Contains(filterKeyword) || 
                    u.FirstName.Contains(filterKeyword) || u.LastName.Contains(filterKeyword));

                if(userFilterModel.Department.HasValue)
                    query = query.Where(u => u.DeptId == userFilterModel.Department.Value);

                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<UserViewModel>(_mapper.ConfigurationProvider);
                var paginatedResult = await PaginatedList<UserViewModel>.CreateAsync(projectedQuery, userFilterModel.PageIndex, userFilterModel.PageSize);

                return Result<PaginatedList<UserViewModel>>.Success(paginatedResult);


            }
            catch (Exception ex)
            {
                return Result<PaginatedList<UserViewModel>>.Failure($"Error filtering users: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<UserViewModel>>> GetAllUsersForSendFeedbackAsync(int pageIndex, int pageSize)
        {
            try
            {
                var query = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => !u.IsDeleted)
                    .OrderByDescending(u => u.CreatedDate).ToListAsync();
                var pageEntities = await PaginatedList<AppUser>.CreateAsync(
                    query.AsQueryable(),
                    pageIndex,
                    pageSize
                );
                if(pageEntities == null || !pageEntities.Any())
                {
                    return Result<PaginatedList<UserViewModel>>.Failure("No users found for feedback.");
                }
                var pageViewModels = new PaginatedList<UserViewModel>(
                    _mapper.Map<List<UserViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );
                return Result<PaginatedList<UserViewModel>>.Success(pageViewModels);
            }
            catch
            {
                return Result<PaginatedList<UserViewModel>>.Failure("Error retrieving users for feedback.");
            }
        }

        public async Task<Result<List<UserViewModel>>> GetUserByListUserId(List<int> userId, int organizationId)
        {
            try
            {
                if (userId == null || !userId.Any())
                {
                    return Result<List<UserViewModel>>.Failure("User ID list cannot be null or empty.");
                }
                var users = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => userId.Contains(u.Id) && !u.IsDeleted && u.OrganizationId == organizationId)
                    .ToListAsync();
                if (users == null || !users.Any())
                {
                    return Result<List<UserViewModel>>.Failure("No users found for the provided IDs.");
                }
                var userViewModels = _mapper.Map<List<UserViewModel>>(users);
                return Result<List<UserViewModel>>.Success(userViewModels);
            }
            catch (Exception)
            {
                return Result<List<UserViewModel>>.Failure("Error retrieving user by list of user IDs.");
            }
        }

        public async Task<Result<UserViewModel>> GetUserById(int userId)
        {
            try
            {
                // Nếu không có trong cache, truy vấn từ database
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

                if (user == null)
                {
                    return new Result<UserViewModel>
                    {
                        IsSuccess = false,
                        Error = $"User with ID {userId} not found."
                    };
                }

                var userViewModel = _mapper.Map<UserViewModel>(user);



                string serializedData = JsonSerializer.Serialize(userViewModel);


                return new Result<UserViewModel>
                {
                    IsSuccess = true,
                    Data = userViewModel
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user with ID: {UserId}", userId);
                return new Result<UserViewModel>
                {
                    IsSuccess = false,
                    Error = $"Error retrieving user: {ex.Message}"
                };
            }
        }
    }
}
