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

        // User Management CRUD Methods

        public async Task<Result<PaginatedList<UserManageModel>>> GetUsersManagementAsync(int pageIndex, int pageSize, string? keyword = null, int? organizationId = null, int? departmentId = null, int? roleId = null)
        {
            _logger.LogInformation("Getting users management with pagination. PageIndex: {PageIndex}, PageSize: {PageSize}, Keyword: {Keyword}, OrganizationId: {OrganizationId}, DepartmentId: {DepartmentId}, RoleId: {RoleId}", 
                pageIndex, pageSize, keyword, organizationId, departmentId, roleId);

            try
            {
                var query = _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .Where(u => !u.IsDeleted);

                // Apply filters
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(u => u.FirstName.Contains(keyword) || 
                                           u.LastName.Contains(keyword) || 
                                           u.UserName.Contains(keyword) ||
                                           u.Email.Contains(keyword) ||
                                           (u.FirstName + " " + u.LastName).Contains(keyword));
                }

                if (organizationId.HasValue)
                {
                    query = query.Where(u => u.OrganizationId == organizationId.Value);
                }

                if (departmentId.HasValue)
                {
                    query = query.Where(u => u.DeptId == departmentId.Value);
                }

                if (roleId.HasValue)
                {
                    query = query.Where(u => u.RoleId == roleId.Value);
                }

                query = query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName);

                var paginatedUsers = await PaginatedList<AppUser>.CreateAsync(query, pageIndex, pageSize);

                var userManageModels = new List<UserManageModel>();

                foreach (var user in paginatedUsers)
                {
                    var manageModel = _mapper.Map<UserManageModel>(user);
                    userManageModels.Add(manageModel);
                }

                var result = new PaginatedList<UserManageModel>(
                    userManageModels,
                    paginatedUsers.TotalPages,
                    paginatedUsers.PageIndex,
                    pageSize
                );

                _logger.LogInformation("Successfully retrieved {Count} users for management", userManageModels.Count);
                return Result<PaginatedList<UserManageModel>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users management");
                return Result<PaginatedList<UserManageModel>>.Failure($"Lỗi khi lấy danh sách người dùng: {ex.Message}");
            }
        }

        public async Task<Result<UserManageModel>> GetUserManagementByIdAsync(int id)
        {
            _logger.LogInformation("Getting user management by ID: {Id}", id);

            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

                if (user == null)
                {
                    return Result<UserManageModel>.Failure("Không tìm thấy người dùng");
                }

                var manageModel = _mapper.Map<UserManageModel>(user);

                _logger.LogInformation("Successfully retrieved user management: {UserName}", user.UserName);
                return Result<UserManageModel>.Success(manageModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user management by ID: {Id}", id);
                return Result<UserManageModel>.Failure($"Lỗi khi lấy thông tin người dùng: {ex.Message}");
            }
        }

        public async Task<Result<UserManageModel>> CreateUserAsync(UserAddModel model, int createdBy)
        {
            _logger.LogInformation("Creating user: {UserName} by user {CreatedBy}", model.UserName, createdBy);

            try
            {
                // Check if username already exists
                var existingUsername = await _userManager.FindByNameAsync(model.UserName);
                if (existingUsername != null)
                {
                    return Result<UserManageModel>.Failure("Tên đăng nhập đã tồn tại");
                }

                // Check if email already exists
                var existingEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingEmail != null)
                {
                    return Result<UserManageModel>.Failure("Email đã tồn tại");
                }

                // Check if organization exists
                var organizationExists = await _unitOfWork.OrganizationRepository.GetQuery()
                    .AnyAsync(o => o.Id == model.OrganizationId && !o.IsDeleted);

                if (!organizationExists)
                {
                    return Result<UserManageModel>.Failure("Tổ chức không tồn tại");
                }

                // Check if department exists (if provided)
                if (model.DeptId.HasValue)
                {
                    var departmentExists = await _unitOfWork.DepartmentRepository.GetQuery()
                        .AnyAsync(d => d.Id == model.DeptId.Value && !d.IsDeleted);

                    if (!departmentExists)
                    {
                        return Result<UserManageModel>.Failure("Phòng ban không tồn tại");
                    }
                }

                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Dob = model.Dob,
                    Gender = model.Gender,
                    Status = model.Status,
                    OrganizationId = model.OrganizationId,
                    DeptId = model.DeptId,
                    RoleId = model.RoleId,
                    EmailConfirmed = true, // Auto confirm for admin created users
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    CreatedDate = DateTimeOffset.Now,
                    ModifiedDate = DateTimeOffset.Now,
                    IsDeleted = false
                };

                var createResult = await _userManager.CreateAsync(user, model.Password);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return Result<UserManageModel>.Failure($"Lỗi khi tạo người dùng: {errors}");
                }

                _logger.LogInformation("Successfully created user: {UserName} with ID: {Id}", user.UserName, user.Id);

                // Return the created user
                var result = await GetUserManagementByIdAsync(user.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user: {UserName}", model.UserName);
                return Result<UserManageModel>.Failure($"Lỗi khi tạo người dùng: {ex.Message}");
            }
        }

        public async Task<Result<UserManageModel>> CreateAdminAsync(AdminCreateModel model, int createdBy)
        {

            _logger.LogInformation("Creating admin user: {Email} by user {CreatedBy}", model.Email, createdBy);

            try
            {
                // Basic email format validation (DataAnnotations already applied, but double-check)
                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    return Result<UserManageModel>.Failure("Email là bắt buộc");
                }
                var emailAttr = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();
                if (!emailAttr.IsValid(model.Email))
                {
                    return Result<UserManageModel>.Failure("Định dạng email không hợp lệ");
                }

                // Check duplicate email
                var existingByEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingByEmail != null)
                {
                    return Result<UserManageModel>.Failure("Email đã tồn tại");
                }

                // Optional: use email as username if no explicit username is required
                var userName = model.Email;

                // Validate foreign keys
                var orgExists = await _unitOfWork.OrganizationRepository.GetQuery()
                    .AnyAsync(o => o.Id == model.OrganizationId && !o.IsDeleted);
                if (!orgExists)
                {
                    return Result<UserManageModel>.Failure("Tổ chức không tồn tại");
                }

                if (model.DeptId.HasValue)
                {
                    var deptExists = await _unitOfWork.DepartmentRepository.GetQuery()
                        .AnyAsync(d => d.Id == model.DeptId.Value && !d.IsDeleted);
                    if (!deptExists)
                    {
                        return Result<UserManageModel>.Failure("Phòng ban không tồn tại");
                    }
                }

                var roleExists = await _unitOfWork.AppRoleRepository.GetQuery()
                    .AnyAsync(r => r.Id == model.RoleId && !r.IsDeleted);
                if (!roleExists)
                {
                    return Result<UserManageModel>.Failure("Vai trò không tồn tại");
                }

                // Use default avatar URL
                string avatarUrl = "https://th.bing.com/th/id/R.62e588c811f31b4d91ffbfd540637a94?rik=l3epYTEkHZV7nQ&pid=ImgRaw&r=0";

                var user = new AppUser
                {
                    UserName = userName,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Avatar = avatarUrl,
                    Dob = model.Dob,
                    Gender = model.Gender,
                    Status = 1, // Active
                    OrganizationId = model.OrganizationId,
                    DeptId = model.DeptId,
                    RoleId = model.RoleId,
                    EmailConfirmed = true, // Admin created, no email verification required
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    IsDeleted = false
                };

                IdentityResult createResult;
                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    // Create with password
                    createResult = await _userManager.CreateAsync(user, model.Password);
                }
                else
                {
                    // Create without password; HasPassword will be false
                    createResult = await _userManager.CreateAsync(user);
                }

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return Result<UserManageModel>.Failure($"Lỗi khi tạo tài khoản admin: {errors}");
                }

                // Map to management view
                var created = await _unitOfWork.AppUserRepository.GetQuery()
                    .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);
                var manageVm = _mapper.Map<UserManageModel>(created);
                return Result<UserManageModel>.Success(manageVm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating admin user: {Email}", model.Email);
                return Result<UserManageModel>.Failure($"Lỗi khi tạo tài khoản admin: {ex.Message}");
            }
        }

        public async Task<Result<UserManageModel>> UpdateUserAsync(UserUpdateModel model, int modifiedBy)
        {
            _logger.LogInformation("Updating user ID: {Id} by user {ModifiedBy}", model.Id, modifiedBy);

            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == model.Id && !u.IsDeleted);

                if (user == null)
                {
                    return Result<UserManageModel>.Failure("Không tìm thấy người dùng");
                }

                // Check if username already exists (exclude current user)
                var existingUsername = await _userManager.FindByNameAsync(model.UserName);
                if (existingUsername != null && existingUsername.Id != model.Id)
                {
                    return Result<UserManageModel>.Failure("Tên đăng nhập đã tồn tại");
                }

                // Check if email already exists (exclude current user)
                var existingEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingEmail != null && existingEmail.Id != model.Id)
                {
                    return Result<UserManageModel>.Failure("Email đã tồn tại");
                }

                // Check if organization exists
                var organizationExists = await _unitOfWork.OrganizationRepository.GetQuery()
                    .AnyAsync(o => o.Id == model.OrganizationId && !o.IsDeleted);

                if (!organizationExists)
                {
                    return Result<UserManageModel>.Failure("Tổ chức không tồn tại");
                }

                // Check if department exists (if provided)
                if (model.DeptId.HasValue)
                {
                    var departmentExists = await _unitOfWork.DepartmentRepository.GetQuery()
                        .AnyAsync(d => d.Id == model.DeptId.Value && !d.IsDeleted);

                    if (!departmentExists)
                    {
                        return Result<UserManageModel>.Failure("Phòng ban không tồn tại");
                    }
                }

                // Update user
                user.UserName = model.UserName;
                user.Email = model.Email;
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Dob = model.Dob;
                user.Gender = model.Gender;
                user.Status = model.Status;
                user.OrganizationId = model.OrganizationId;
                user.DeptId = model.DeptId;
                user.RoleId = model.RoleId;
                user.ModifiedBy = modifiedBy;
                user.ModifiedDate = DateTimeOffset.Now;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully updated user: {UserName} with ID: {Id}", user.UserName, user.Id);

                // Return the updated user
                var result = await GetUserManagementByIdAsync(user.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user ID: {Id}", model.Id);
                return Result<UserManageModel>.Failure($"Lỗi khi cập nhật người dùng: {ex.Message}");
            }
        }

        public async Task<Result<bool>> CanDeleteUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

                if (user == null)
                {
                    return Result<bool>.Failure("Không tìm thấy người dùng");
                }

                // Check if user has created any documents
                var hasDocuments = await _unitOfWork.DocumentRepository.GetQuery()
                    .AnyAsync(d => d.CreatedBy == id && !d.IsDeleted);

                if (hasDocuments)
                {
                    return Result<bool>.Failure("Không thể xóa người dùng vì đã tạo document");
                }

                // Check if user has document shares
                var hasDocumentShares = await _unitOfWork.DocumentShareRepository.GetQuery()
                    .AnyAsync(ds => (ds.CreatedBy == id || ds.UserId == id) && !ds.IsDeleted);

                if (hasDocumentShares)
                {
                    return Result<bool>.Failure("Không thể xóa người dùng vì có liên quan đến chia sẻ document");
                }

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user can be deleted: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi kiểm tra khả năng xóa người dùng: {ex.Message}");
            }
        }

        public async Task<Result<bool>> SoftDeleteUserAsync(int id, int deletedBy)
        {
            _logger.LogInformation("Soft deleting user ID: {Id} by user {DeletedBy}", id, deletedBy);

            try
            {
                // Check if user can be deleted
                var canDeleteResult = await CanDeleteUserAsync(id);
                if (!canDeleteResult.IsSuccess)
                {
                    return canDeleteResult;
                }

                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

                if (user == null)
                {
                    return Result<bool>.Failure("Không tìm thấy người dùng");
                }

                // Soft delete the user
                user.IsDeleted = true;
                user.DeleteAt = DateTimeOffset.Now;
                user.ModifiedBy = deletedBy;
                user.ModifiedDate = DateTimeOffset.Now;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully soft deleted user: {UserName} with ID: {Id}", user.UserName, user.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft deleting user ID: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi xóa người dùng: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RestoreUserManagementAsync(int id, int restoredBy)
        {
            _logger.LogInformation("Restoring user ID: {Id} by user {RestoredBy}", id, restoredBy);

            try
            {
                var user = await _unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted);

                if (user == null)
                {
                    return Result<bool>.Failure("Không tìm thấy người dùng đã xóa");
                }

                // Check if username conflicts with existing users
                var existingUsername = await _userManager.FindByNameAsync(user.UserName);
                if (existingUsername != null && existingUsername.Id != id)
                {
                    return Result<bool>.Failure("Không thể khôi phục vì tên đăng nhập đã tồn tại");
                }

                // Check if email conflicts with existing users
                var existingEmail = await _userManager.FindByEmailAsync(user.Email);
                if (existingEmail != null && existingEmail.Id != id)
                {
                    return Result<bool>.Failure("Không thể khôi phục vì email đã tồn tại");
                }

                // Restore the user
                user.IsDeleted = false;
                user.DeleteAt = null;
                user.ModifiedBy = restoredBy;
                user.ModifiedDate = DateTimeOffset.Now;

                _unitOfWork.AppUserRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Successfully restored user: {UserName} with ID: {Id}", user.UserName, user.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring user ID: {Id}", id);
                return Result<bool>.Failure($"Lỗi khi khôi phục người dùng: {ex.Message}");
            }
        }
    }
}
