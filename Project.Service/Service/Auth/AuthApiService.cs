using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Project.Model.Model.AuthModel;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using AutoMapper;

namespace Project.Service.Service.Auth
{
    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthApiService> _logger;
        private readonly string _authApiBaseUrl;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<AppUser> _passwordHasher;

        public AuthApiService(
            HttpClient httpClient,
            ILogger<AuthApiService> logger,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher<AppUser> passwordHasher)
        {
            _httpClient = httpClient;
            _logger = logger;
            _authApiBaseUrl = configuration["AuthApi:BaseUrl"] ?? "http://localhost:9999";
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Starting login process for user: {Username}", request.UserName);

                // Serialize request với camelCase
                var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_authApiBaseUrl}/api/Auth/loginAuth", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("Auth API Response Status: {StatusCode}", response.StatusCode);
                _logger.LogInformation("Auth API Response Content: {ResponseContent}", responseContent);

                if (response.IsSuccessStatusCode)
                {
                    // Deserialize với camelCase và case insensitive
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        PropertyNameCaseInsensitive = true
                    });

                    _logger.LogInformation("Deserialized Success: {Success}", loginResponse?.Success);
                    _logger.LogInformation("Deserialized Message: {Message}", loginResponse?.Message);
                    _logger.LogInformation("UserData is null: {IsNull}", loginResponse?.UserData == null);

                    if (loginResponse?.UserData != null)
                    {
                        _logger.LogInformation("UserData - Username: {Username}, Email: {Email}",
                            loginResponse.UserData.UserName, loginResponse.UserData.Email);
                    }

                    // Đồng bộ user data nếu login thành công
                    if (loginResponse?.Success == true && loginResponse.UserData != null)
                    {
                        var syncResult = await SyncUserDataAsync(loginResponse.UserData, request.Password);
                        if (syncResult)
                        {
                            _logger.LogInformation("User data synced successfully for: {Username}", request.UserName);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to sync user data for: {Username}", request.UserName);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Login failed or UserData is null for: {Username}", request.UserName);
                    }

                    return loginResponse ?? new LoginResponse
                    {
                        Success = false,
                        Message = "Không thể parse response từ Auth API"
                    };
                }
                else
                {
                    _logger.LogError("Auth API returned error: {StatusCode} - {Content}", response.StatusCode, responseContent);

                    try
                    {
                        var errorResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            PropertyNameCaseInsensitive = true
                        });
                        return errorResponse ?? new LoginResponse
                        {
                            Success = false,
                            Message = $"Auth API trả về lỗi: {response.StatusCode}"
                        };
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Failed to parse error response from Auth API");
                        return new LoginResponse
                        {
                            Success = false,
                            Message = $"Lỗi kết nối đến Auth API: {response.StatusCode}"
                        };
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error when calling Auth API for user: {Username}", request.UserName);
                return new LoginResponse
                {
                    Success = false,
                    Message = "Không thể kết nối đến Auth API. Vui lòng thử lại sau."
                };
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout when calling Auth API for user: {Username}", request.UserName);
                return new LoginResponse
                {
                    Success = false,
                    Message = "Timeout khi gọi Auth API. Vui lòng thử lại sau."
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON parsing error for user: {Username}", request.UserName);
                return new LoginResponse
                {
                    Success = false,
                    Message = "Lỗi xử lý dữ liệu từ Auth API."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when calling Auth API for user: {Username}", request.UserName);
                return new LoginResponse
                {
                    Success = false,
                    Message = "Có lỗi không mong muốn xảy ra. Vui lòng thử lại sau."
                };
            }
        }

        public async Task<bool> SyncUserDataAsync(UserDataFromAuth userData, string plainPassword = null)
        {
            try
            {
                _logger.LogInformation("Starting user data sync for email: {Email}, username: {Username}",
                    userData.Email, userData.UserName);

                // Validate dữ liệu đầu vào
                if (!ValidateUserData(userData))
                {
                    _logger.LogError("User data validation failed for: {Email}", userData.Email);
                    return false;
                }

                // Tìm user theo email hoặc username
                var existingUser = await FindExistingUserAsync(userData);

                if (existingUser == null)
                {
                    // Tạo user mới
                    var createResult = await CreateNewUserAsync(userData, plainPassword);
                    if (createResult)
                    {
                        _logger.LogInformation("Created new user: {Email}", userData.Email);
                    }
                    return createResult;
                }
                else
                {
                    // Cập nhật user hiện tại
                    var updateResult = await UpdateExistingUserAsync(existingUser, userData, plainPassword);
                    if (updateResult)
                    {
                        _logger.LogInformation("Updated user data: {Email}", userData.Email);
                    }
                    else
                    {
                        _logger.LogInformation("No changes detected for user: {Email}", userData.Email);
                    }
                    return true; // Coi như thành công nếu không có lỗi
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing user data for email: {Email}", userData.Email);
                return false;
            }
        }

        private async Task<AppUser> FindExistingUserAsync(UserDataFromAuth userData)
        {
            return await _unitOfWork.AppUserRepository.GetQuery()
                .Include(u => u.Role)
                .Include(u => u.Organization)
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u =>
                    (u.Email == userData.Email || u.UserName == userData.UserName) &&
                    !u.IsDeleted);
        }

        private async Task<bool> CreateNewUserAsync(UserDataFromAuth userData, string plainPassword = null)
        {
            try
            {
                _logger.LogInformation("Creating new user: {Username} - {Email}", userData.UserName, userData.Email);

                var newUser = new AppUser
                {
                    // Basic Identity fields
                    UserName = userData.UserName,
                    NormalizedUserName = userData.UserName?.ToUpperInvariant(),
                    Email = userData.Email,
                    NormalizedEmail = userData.Email?.ToUpperInvariant(),
                    EmailConfirmed = true,
                    PhoneNumber = userData.PhoneNumber,
                    PhoneNumberConfirmed = !string.IsNullOrEmpty(userData.PhoneNumber),
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    TwoFactorEnabled = false,

                    // Custom fields
                    FirstName = userData.FirstName,
                    LastName = userData.LastName,
                    Avatar = userData.Avatar,
                    Status = userData.Status,
                    Gender = userData.Gender ?? false,
                    Dob = userData.Dob,

                    // Foreign Keys
                    RoleId = await GetRoleIdByNameAsync(userData.RoleName),
                    OrganizationId = await GetOrganizationIdByNameAsync(userData.OrganizationName),
                    DeptId = await GetDepartmentIdByNameAsync(userData.DepartmentName),

                    // Audit fields
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = 1, // System user
                    ModifiedBy = 1,
                    IsDeleted = false
                };

                // Set password
                await SetUserPasswordAsync(newUser, plainPassword);

                // Save user
                _unitOfWork.AppUserRepository.Add(newUser);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("User created successfully with ID: {UserId}", newUser.Id);

                // Sync permissions từ Auth API
                if (userData.AllPermissions != null && userData.AllPermissions.Any())
                {
                    await SyncUserPermissionsAsync(newUser.Id, userData.AllPermissions);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new user: {Email}", userData.Email);
                return false;
            }
        }

        private async Task<bool> UpdateExistingUserAsync(AppUser existingUser, UserDataFromAuth userData, string plainPassword = null)
        {
            try
            {
                _logger.LogInformation("Updating existing user: {UserId} - {Email}", existingUser.Id, existingUser.Email);

                bool hasChanges = false;
                var changeLog = new List<string>();

                // Compare and update UserName
                if (existingUser.UserName != userData.UserName)
                {
                    changeLog.Add($"UserName: '{existingUser.UserName}' -> '{userData.UserName}'");
                    existingUser.UserName = userData.UserName;
                    existingUser.NormalizedUserName = userData.UserName?.ToUpperInvariant();
                    hasChanges = true;
                }

                // Compare and update Email
                if (existingUser.Email != userData.Email)
                {
                    changeLog.Add($"Email: '{existingUser.Email}' -> '{userData.Email}'");
                    existingUser.Email = userData.Email;
                    existingUser.NormalizedEmail = userData.Email?.ToUpperInvariant();
                    hasChanges = true;
                }

                // Compare and update FirstName
                if (existingUser.FirstName != userData.FirstName)
                {
                    changeLog.Add($"FirstName: '{existingUser.FirstName}' -> '{userData.FirstName}'");
                    existingUser.FirstName = userData.FirstName;
                    hasChanges = true;
                }

                // Compare and update LastName
                if (existingUser.LastName != userData.LastName)
                {
                    changeLog.Add($"LastName: '{existingUser.LastName}' -> '{userData.LastName}'");
                    existingUser.LastName = userData.LastName;
                    hasChanges = true;
                }

                // Compare and update PhoneNumber
                if (existingUser.PhoneNumber != userData.PhoneNumber)
                {
                    changeLog.Add($"PhoneNumber: '{existingUser.PhoneNumber}' -> '{userData.PhoneNumber}'");
                    existingUser.PhoneNumber = userData.PhoneNumber;
                    existingUser.PhoneNumberConfirmed = !string.IsNullOrEmpty(userData.PhoneNumber);
                    hasChanges = true;
                }

                // Compare and update Avatar
                if (existingUser.Avatar != userData.Avatar)
                {
                    changeLog.Add($"Avatar: '{existingUser.Avatar}' -> '{userData.Avatar}'");
                    existingUser.Avatar = userData.Avatar;
                    hasChanges = true;
                }

                // Update status
                if (existingUser.Status != userData.Status)
                {
                    changeLog.Add($"Status: {existingUser.Status} -> {userData.Status}");
                    existingUser.Status = userData.Status;
                    hasChanges = true;
                }

                // Update gender if provided
                if (userData.Gender.HasValue && existingUser.Gender != userData.Gender.Value)
                {
                    changeLog.Add($"Gender: {existingUser.Gender} -> {userData.Gender.Value}");
                    existingUser.Gender = userData.Gender.Value;
                    hasChanges = true;
                }

                // Update date of birth if provided
                if (userData.Dob.HasValue && existingUser.Dob != userData.Dob.Value)
                {
                    changeLog.Add($"Dob: {existingUser.Dob} -> {userData.Dob.Value}");
                    existingUser.Dob = userData.Dob.Value;
                    hasChanges = true;
                }

                // Update password if provided
                if (!string.IsNullOrEmpty(plainPassword))
                {
                    var passwordChanged = await UpdateUserPasswordAsync(existingUser, plainPassword);
                    if (passwordChanged)
                    {
                        changeLog.Add("Password: Updated");
                        hasChanges = true;
                    }
                }

                // Update role
                var newRoleId = await GetRoleIdByNameAsync(userData.RoleName);
                if (existingUser.RoleId != newRoleId)
                {
                    var oldRoleName = existingUser.Role?.Name ?? "NULL";
                    changeLog.Add($"Role: '{oldRoleName}' (ID: {existingUser.RoleId}) -> '{userData.RoleName}' (ID: {newRoleId})");
                    existingUser.RoleId = newRoleId;
                    hasChanges = true;
                }

                // Update organization
                var newOrgId = await GetOrganizationIdByNameAsync(userData.OrganizationName);
                if (existingUser.OrganizationId != newOrgId)
                {
                    var oldOrgName = existingUser.Organization?.Name ?? "NULL";
                    changeLog.Add($"Organization: '{oldOrgName}' (ID: {existingUser.OrganizationId}) -> '{userData.OrganizationName}' (ID: {newOrgId})");
                    existingUser.OrganizationId = newOrgId;
                    hasChanges = true;
                }

                // Update department
                var newDeptId = await GetDepartmentIdByNameAsync(userData.DepartmentName);
                if (existingUser.DeptId != newDeptId)
                {
                    var oldDeptName = existingUser.Department?.Name ?? "NULL";
                    changeLog.Add($"Department: '{oldDeptName}' (ID: {existingUser.DeptId}) -> '{userData.DepartmentName}' (ID: {newDeptId})");
                    existingUser.DeptId = newDeptId;
                    hasChanges = true;
                }

                // Save changes if any
                if (hasChanges)
                {
                    existingUser.ModifiedDate = DateTimeOffset.UtcNow;
                    existingUser.ModifiedBy = 1; // System user
                    _unitOfWork.AppUserRepository.Update(existingUser);
                    await _unitOfWork.SaveChangesAsync();

                    _logger.LogInformation("User {UserId} updated. Changes: {Changes}",
                        existingUser.Id, string.Join("; ", changeLog));
                }

                // Always sync permissions (they might change independently)
                if (userData.AllPermissions != null && userData.AllPermissions.Any())
                {
                    await SyncUserPermissionsAsync(existingUser.Id, userData.AllPermissions);
                }

                return hasChanges;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {Email}", userData.Email);
                return false;
            }
        }

        private async Task SetUserPasswordAsync(AppUser user, string plainPassword)
        {
            if (!string.IsNullOrEmpty(plainPassword))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, plainPassword);
                _logger.LogInformation("Password set for user: {Email}", user.Email);
            }
            else
            {
                var defaultPassword = GenerateDefaultPassword();
                user.PasswordHash = _passwordHasher.HashPassword(user, defaultPassword);
                _logger.LogWarning("Default password '{DefaultPassword}' generated for user: {Email}",
                    defaultPassword, user.Email);
            }
        }

        private async Task<bool> UpdateUserPasswordAsync(AppUser user, string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
                return false;

            try
            {
                // Verify if password is different from current one
                var verificationResult = PasswordVerificationResult.Failed;

                if (!string.IsNullOrEmpty(user.PasswordHash))
                {
                    verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, plainPassword);
                }

                // Update password if it's different or user has no password
                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    user.PasswordHash = _passwordHasher.HashPassword(user, plainPassword);
                    _logger.LogInformation("Password updated for user: {Email}", user.Email);
                    return true;
                }

                _logger.LogInformation("Password unchanged for user: {Email}", user.Email);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating password for user: {Email}", user.Email);
                return false;
            }
        }

        private async Task SyncUserPermissionsAsync(int userId, List<string> permissionCodes)
        {
            try
            {
                _logger.LogInformation("Syncing permissions for user {UserId}. Permission codes: [{Permissions}]",
                    userId, string.Join(", ", permissionCodes));

                // Get current user permissions
                var existingUserPermissions = await _unitOfWork.UserPermissionRepository.GetQuery()
                    .Include(up => up.Permission)
                    .Where(up => up.UserId == userId && !up.IsDeleted)
                    .ToListAsync();

                // Get permission IDs from codes
                var newPermissionIds = new List<int>();
                var notFoundPermissions = new List<string>();

                foreach (var code in permissionCodes)
                {
                    var permission = await _unitOfWork.PermissionRepository.GetQuery()
                        .FirstOrDefaultAsync(p => p.Code == code && !p.IsDeleted);

                    if (permission != null)
                    {
                        newPermissionIds.Add(permission.Id);
                    }
                    else
                    {
                        notFoundPermissions.Add(code);
                    }
                }

                if (notFoundPermissions.Any())
                {
                    _logger.LogWarning("Permissions not found: [{NotFoundPermissions}]",
                        string.Join(", ", notFoundPermissions));
                }

                // Remove permissions that are no longer in the new list
                var permissionsToRemove = existingUserPermissions
                    .Where(up => !newPermissionIds.Contains(up.PermissionId))
                    .ToList();

                foreach (var permission in permissionsToRemove)
                {
                    permission.IsDeleted = true;
                    permission.DeleteAt = DateTimeOffset.UtcNow;
                    permission.ModifiedDate = DateTimeOffset.UtcNow;
                    permission.ModifiedBy = 1; // System user
                }

                // Add new permissions
                var existingPermissionIds = existingUserPermissions
                    .Where(up => !up.IsDeleted)
                    .Select(up => up.PermissionId)
                    .ToList();

                var permissionsToAdd = newPermissionIds
                    .Where(id => !existingPermissionIds.Contains(id))
                    .ToList();

                foreach (var permissionId in permissionsToAdd)
                {
                    var newUserPermission = new UserPermission
                    {
                        UserId = userId,
                        PermissionId = permissionId,
                        ProvideUser = 1, // System user
                        FromDatetime = DateTime.Now,
                        ToDatetime = null, // Permanent from auth system
                        IsForever = true,
                        IsExpired = false,
                        CreatedDate = DateTimeOffset.UtcNow,
                        CreatedBy = 1,
                        ModifiedDate = DateTimeOffset.UtcNow,
                        ModifiedBy = 1,
                        IsDeleted = false
                    };

                    _unitOfWork.UserPermissionRepository.Add(newUserPermission);
                }

                // Save changes
                if (permissionsToRemove.Any())
                {
                    _unitOfWork.UserPermissionRepository.UpdateRange(permissionsToRemove);
                }

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Synced permissions for user {UserId}: Added {AddedCount}, Removed {RemovedCount}",
                    userId, permissionsToAdd.Count, permissionsToRemove.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing user permissions for user {UserId}", userId);
                throw;
            }
        }

        private async Task<int?> GetRoleIdByNameAsync(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                _logger.LogWarning("Role name is null or empty");
                return null;
            }

            try
            {
                var role = await _unitOfWork.AppRoleRepository.GetQuery()
                    .FirstOrDefaultAsync(r => r.Name == roleName && !r.IsDeleted);

                if (role == null)
                {
                    _logger.LogWarning("Role not found: {RoleName}", roleName);
                }

                return role?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role ID for: {RoleName}", roleName);
                return null;
            }
        }

        private async Task<int?> GetOrganizationIdByNameAsync(string organizationName)
        {
            if (string.IsNullOrEmpty(organizationName))
            {
                _logger.LogWarning("Organization name is null or empty");
                return null;
            }

            try
            {
                var organization = await _unitOfWork.OrganizationRepository.GetQuery()
                    .FirstOrDefaultAsync(o => o.Name == organizationName && !o.IsDeleted);

                if (organization == null)
                {
                    _logger.LogWarning("Organization not found: {OrganizationName}", organizationName);
                }

                return organization?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization ID for: {OrganizationName}", organizationName);
                return null;
            }
        }

        private async Task<int?> GetDepartmentIdByNameAsync(string departmentName)
        {
            if (string.IsNullOrEmpty(departmentName))
            {
                _logger.LogWarning("Department name is null or empty");
                return null;
            }

            try
            {
                var department = await _unitOfWork.DepartmentRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.Name == departmentName && !d.IsDeleted);

                if (department == null)
                {
                    _logger.LogWarning("Department not found: {DepartmentName}", departmentName);
                }

                return department?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department ID for: {DepartmentName}", departmentName);
                return null;
            }
        }

        private string GenerateDefaultPassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";
            var random = new Random();
            var password = new string(Enumerable.Repeat(chars, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return password;
        }

        private bool ValidateUserData(UserDataFromAuth userData)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(userData.UserName))
                errors.Add("Username is required");

            if (string.IsNullOrEmpty(userData.Email))
                errors.Add("Email is required");

            if (string.IsNullOrEmpty(userData.FirstName))
                errors.Add("FirstName is required");

            if (string.IsNullOrEmpty(userData.LastName))
                errors.Add("LastName is required");

            if (errors.Any())
            {
                _logger.LogWarning("User data validation failed: {Errors}", string.Join(", ", errors));
                return false;
            }

            return true;
        }
    }
}
