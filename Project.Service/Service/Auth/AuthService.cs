using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Service.Service.Email;
using Project.Shared.Common;
using Project.Data.Constants; // Thêm dòng này
using Project.Model.Model.AuthModel; // Thêm dòng này

namespace Project.Service.Service.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<AuthService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        // Sử dụng AppRefreshTokenRepository từ UnitOfWork
        private readonly IBaseRepository<AppRefreshToken> _refreshTokenRepository;

        public AuthService(
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailSender emailSender,
            ILogger<AuthService> logger,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            // Khởi tạo _refreshTokenRepository từ UnitOfWork
            _refreshTokenRepository = _unitOfWork.AppRefreshTokenRepository;
        }







        public async Task<Result<AuthResponseModel>> LoginWithSeededRoleAsync(string roleName)
        {
            _logger.LogInformation("Attempting to login with seeded role: {RoleName}", roleName);

            // Mật khẩu mặc định cho tất cả các tài khoản seed
            const string seededPassword = "Password123!";

            // Tìm người dùng dựa trên roleName
            // Chúng ta sẽ lấy người dùng đầu tiên tìm thấy với role đó
            AppUser userToLogin = null;

            switch (roleName.ToLower())
            {
                case "org_leader": // Trưởng đơn vị
                    userToLogin = await _userManager.Users
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Org_leader" && !u.IsDeleted);
                    break;
                case "sub_org_leader": // Phó trưởng đơn vị
                    userToLogin = await _userManager.Users
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Sub_org_leader" && !u.IsDeleted);
                    break;
                case "dept_leader": // Trưởng phòng ban (lấy của phòng A)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Dept_leader" && u.Department.Name == "Department A" && !u.IsDeleted);
                    break;
                case "sub_dept_leader": // Phó phòng ban (lấy của phòng A)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Sub_dept_leader" && u.Department.Name == "Department A" && !u.IsDeleted);
                    break;
                case "team_leader": // Tổ trưởng (lấy của phòng A)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Team_leader" && u.Department.Name == "Department A" && !u.IsDeleted);
                    break;
                case "doc_handler": // Chuyên viên (lấy của phòng A)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Doc_handler" && u.Department.Name == "Department A" && !u.IsDeleted);
                    break;
                case "doc_officer": // Văn thư (lấy của tổ chức 1)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Doc_officer" && u.Organization.Name == "Organization A" && !u.IsDeleted);
                    break;
                case "admin_org": // Admin đơn vị (lấy của tổ chức 1)
                    userToLogin = await _userManager.Users
                        .Include(u => u.Organization).Include(u => u.Department).Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Role.Name == "Admin_org" && u.Organization.Name == "Organization A" && !u.IsDeleted);
                    break;
                default:
                    _logger.LogWarning("Invalid seeded role name provided: {RoleName}", roleName);
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = $"Vai trò '{roleName}' không được hỗ trợ hoặc không tìm thấy người dùng mẫu."
                    };
            }

            if (userToLogin == null)
            {
                _logger.LogWarning("No seeded user found for role: {RoleName}", roleName);
                return new Result<AuthResponseModel>
                {
                    IsSuccess = false,
                    Error = $"Không tìm thấy người dùng mẫu cho vai trò '{roleName}'."
                };
            }

            // Gọi phương thức LoginAsync hiện có để xử lý logic đăng nhập đầy đủ
            // Bao gồm kiểm tra mật khẩu, tạo token, lưu refresh token, v.v.
            return await LoginAsync(userToLogin.UserName, seededPassword);
        }



        public async Task<Result<AuthResponseModel>> LoginAsync(string username, string password) // THAY ĐỔI KIỂU TRẢ VỀ
        {
            try
            {
                var user = await _userManager.Users
                    .Include(u => u.Role)
                    .Include(u => u.Organization)
                    .Include(u => u.Department)
                    .FirstOrDefaultAsync(u => (u.UserName == username || u.Email == username) && !u.IsDeleted);

                if (user == null)
                {
                    _logger.LogWarning("User not found: {Username}", username);
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Invalid username or password."
                    };
                }

                // Check if user is verified
                if (!user.EmailConfirmed)
                {
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Please verify your email before logging in."
                    };
                }

                // Check user status
                if (user.Status == 0) // Assuming 0 = inactive
                {
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Your account has been deactivated."
                    };
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

                if (!result.Succeeded)
                {
                    if (result.IsLockedOut)
                    {
                        return new Result<AuthResponseModel>
                        {
                            IsSuccess = false,
                            Error = "Account locked due to multiple failed login attempts."
                        };
                    }

                    _logger.LogWarning("Invalid password for user: {Username}", username);
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Invalid username or password."
                    };
                }

                // Lấy Jti từ Access Token để liên kết với Refresh Token
                var jti = Guid.NewGuid().ToString();
                // Generate JWT Access Token
                var accessToken = await GenerateJwtTokenAsync(user, TimeSpan.FromDays(1), jti); // JWT hết hạn sau 1 ngày

                if (string.IsNullOrEmpty(accessToken))
                {
                    _logger.LogError("Failed to generate JWT token for user: {Username}", username);
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Login failed. Please try again later."
                    };
                }

                // Generate and save Refresh Token
                var refreshToken = GenerateRefreshToken();
                await SaveRefreshTokenAsync(user.Id, refreshToken, jti);

                // Set Access Token in cookie (optional, consider if client-side storage is preferred)
                SetJwtTokenInCookie(accessToken);

                // Update last login
                user.ModifiedDate = DateTimeOffset.UtcNow;
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("User logged in successfully: {Username}", username);
                return new Result<AuthResponseModel>
                {
                    IsSuccess = true,
                    Data = new AuthResponseModel
                    {
                        AccessToken = accessToken,
                        RefreshToken = refreshToken
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {Username}", username);
                return new Result<AuthResponseModel>
                {
                    IsSuccess = false,
                    Error = "An error occurred during login."
                };
            }
        }

        public async Task<Result<bool>> RegisterAsync(AppUser user, string password)
        {
            try
            {
                // Check if email or username already exists
                var existingUser = await _userManager.FindByEmailAsync(user.Email);
                if (existingUser != null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Email already exists."
                    };
                }

                existingUser = await _userManager.FindByNameAsync(user.UserName);
                if (existingUser != null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Username already exists."
                    };
                }

                // Set default values
                user.EmailConfirmed = false;
                user.Status = 1; // Active
                user.CreatedDate = DateTimeOffset.UtcNow;
                user.ModifiedDate = DateTimeOffset.UtcNow;

                // Create user with Identity
                var result = await _userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = errors
                    };
                }

                // Generate email confirmation token
                var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(emailToken));

                // Send verification email
                var verificationLink = $"{_configuration["AppSettings:BaseUrl"]}/api/auth/verify-email?token={encodedToken}&email={user.Email}";

                await _emailSender.SendEmailAsync(user.Email, "Account Verification",
                    $@"
                  <p>Welcome {user.FirstName} {user.LastName}!</p>
                  <p>Thank you for registering. Please verify your account by clicking the link below:</p>
                  <a href='{verificationLink}'>Verify Account</a>
                  <p>This link will expire in 24 hours.</p>
              ");

                _logger.LogInformation("User registered successfully: {Email}", user.Email);
                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", user.Email);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred during registration."
                };
            }
        }

        public async Task<Result<bool>> ConfirmAccountAsync(string email, string code)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User not found."
                    };
                }

                var decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(code));
                var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = errors
                    };
                }

                _logger.LogInformation("Email confirmed for user: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming account for email: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred during email confirmation."
                };
            }
        }

        public async Task<Result<bool>> ForgotPasswordAsync(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    // Don't reveal that the user does not exist
                    return new Result<bool>
                    {
                        IsSuccess = true,
                        Data = true
                    };
                }

                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var encodedToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(resetToken));

                var resetLink = $"{_configuration["AppSettings:BaseUrl"]}/reset-password?token={encodedToken}&email={email}";

                await _emailSender.SendEmailAsync(email, "Password Reset Request",
                    $@"
                  <p>You requested a password reset for your account.</p>
                  <p>Click the link below to reset your password:</p>
                  <a href='{resetLink}'>Reset Password</a>
                  <p>This link will expire in 1 hour.</p>
                  <p>If you did not request this, please ignore this email.</p>
              ");

                _logger.LogInformation("Password reset email sent to: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending password reset email to: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred while sending the password reset email."
                };
            }
        }

        public async Task<Result<bool>> ResetPasswordAsync(string token, string newPassword)
        {
            try
            {
                // Extract email from token or require it as parameter
                var tokenHandler = new JwtSecurityTokenHandler();
                var jsonToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                var email = jsonToken?.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value;

                if (string.IsNullOrEmpty(email))
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Invalid reset token."
                    };
                }

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User not found."
                    };
                }

                var decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var result = await _userManager.ResetPasswordAsync(user, decodedToken, newPassword);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = errors
                    };
                }

                _logger.LogInformation("Password reset successfully for user: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred while resetting the password."
                };
            }
        }

        public async Task<Result<bool>> LogoutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();

                // Lấy UserId từ HttpContext (từ Access Token hiện tại)
                var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    var activeRefreshTokens = await _refreshTokenRepository.GetQuery()
                        .Where(rt => rt.UserId == userId && rt.Revoked == null && rt.Expires > DateTimeOffset.UtcNow && !rt.IsDeleted)
                        .ToListAsync();

                    foreach (var token in activeRefreshTokens)
                    {
                        await RevokeRefreshTokenAsync(token, "User logged out");
                    }
                    _logger.LogInformation("All refresh tokens revoked for user: {UserId}", userId);
                }
                else
                {
                    _logger.LogWarning("Could not retrieve UserId from HttpContext for logout.");
                }

                // Clear JWT token from cookie
                _httpContextAccessor.HttpContext?.Response.Cookies.Delete("JWTToken");
                _httpContextAccessor.HttpContext?.Session.Clear();

                _logger.LogInformation("User logged out successfully");
                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred during logout."
                };
            }
        }

        public async Task<Result<AuthResponseModel>> RefreshTokenAsync(string refreshToken) // THAY ĐỔI KIỂU TRẢ VỀ
        {
            try
            {
                var storedRefreshToken = await GetValidRefreshTokenAsync(refreshToken);
                if (storedRefreshToken == null)
                {
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "Invalid or expired refresh token."
                    };
                }

                var user = await _userManager.FindByIdAsync(storedRefreshToken.UserId.ToString());
                if (user == null || user.IsDeleted)
                {
                    _logger.LogWarning("User not found or deleted for refresh token: {RefreshToken}", refreshToken);
                    return new Result<AuthResponseModel>
                    {
                        IsSuccess = false,
                        Error = "User associated with refresh token not found."
                    };
                }

                // Thu hồi Refresh Token cũ
                await RevokeRefreshTokenAsync(storedRefreshToken, "Used for new token generation");

                // Tạo một Jti duy nhất cho Access Token mới
                var newJti = Guid.NewGuid().ToString();

                // Tạo Access Token mới
                var newAccessToken = await GenerateJwtTokenAsync(user, TimeSpan.FromDays(1), newJti); // JWT hết hạn sau 1 ngày

                // Tạo Refresh Token mới
                var newRefreshToken = GenerateRefreshToken();

                // Lưu Refresh Token mới và liên kết nó với token cũ đã bị thu hồi
                var newAppRefreshToken = new AppRefreshToken
                {
                    UserId = user.Id,
                    Token = newRefreshToken,
                    JwtId = newJti,
                    Created = DateTimeOffset.UtcNow,
                    Expires = DateTimeOffset.UtcNow.AddDays(RefreshTokenConstants.RefreshTokenLifetimeDays),
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    CreatedBy = user.Id,
                    ModifiedBy = user.Id,
                    IsDeleted = false
                };
                 _refreshTokenRepository.Add(newAppRefreshToken);
                await _unitOfWork.SaveChangesAsync();

                // Cập nhật token cũ đã bị thu hồi để tham chiếu đến token mới
                storedRefreshToken.ReplacedByToken = newRefreshToken;
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Refresh token successfully generated new tokens for user: {UserId}", user.Id);
                return new Result<AuthResponseModel>
                {
                    IsSuccess = true,
                    Data = new AuthResponseModel
                    {
                        AccessToken = newAccessToken,
                        RefreshToken = newRefreshToken
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token for refresh token: {RefreshToken}", refreshToken);
                return new Result<AuthResponseModel>
                {
                    IsSuccess = false,
                    Error = "An error occurred while refreshing the token."
                };
            }
        }

        public async Task<Result<string>> LoginWithExternalProvider(string externalUserId, string userName, string email, string provider)
        {
            try
            {
                var user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    // Create new user for external login
                    user = new AppUser
                    {
                        UserName = userName,
                        Email = email,
                        FirstName = userName.Split(' ').FirstOrDefault() ?? userName,
                        LastName = userName.Split(' ').Skip(1).FirstOrDefault() ?? "",
                        EmailConfirmed = true, // External providers usually confirm email
                        Status = 1,
                        CreatedDate = DateTimeOffset.UtcNow,
                        ModifiedDate = DateTimeOffset.UtcNow
                    };

                    var createResult = await _userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        return new Result<string>
                        {
                            IsSuccess = false,
                            Error = errors
                        };
                    }

                    // Add external login info
                    var loginInfo = new UserLoginInfo(provider, externalUserId, provider);
                    await _userManager.AddLoginAsync(user, loginInfo);
                }

                // Generate JWT Token and Refresh Token for external login as well
                var jti = Guid.NewGuid().ToString();
                var accessToken = await GenerateJwtTokenAsync(user, TimeSpan.FromDays(1), jti); // JWT hết hạn sau 1 ngày
                var refreshToken = GenerateRefreshToken();
                await SaveRefreshTokenAsync(user.Id, refreshToken, jti);

                SetJwtTokenInCookie(accessToken);

                return new Result<string> // Cần thay đổi kiểu trả về nếu muốn trả về cả 2 token
                {
                    IsSuccess = true,
                    Data = accessToken // Hiện tại chỉ trả về AccessToken, cần AuthResponseModel để trả về cả 2
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during external login");
                return new Result<string>
                {
                    IsSuccess = false,
                    Error = "An error occurred during external login."
                };
            }
        }

        public async Task<Result<bool>> DecodeEmailVerificationToken(string token)
        {
            try
            {
                var decodedBytes = Convert.FromBase64String(token);
                var email = Encoding.UTF8.GetString(decodedBytes);

                // Extract email from the decoded token (this is simplified)
                // In practice, you might want to use a more secure approach

                return await ConfirmAccountAsync(email, token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decoding email verification token");
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "Invalid verification token."
                };
            }
        }

        public async Task<Result<bool>> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User not found."
                    };
                }

                var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = errors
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
                _logger.LogError(ex, "Error changing password for user: {UserId}", userId);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred while changing the password."
                };
            }
        }

        public async Task<Result<bool>> ResendVerificationEmailAsync(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "User not found."
                    };
                }

                if (user.EmailConfirmed)
                {
                    return new Result<bool>
                    {
                        IsSuccess = false,
                        Error = "Email is already confirmed."
                    };
                }

                var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(emailToken));

                var verificationLink = $"{_configuration["AppSettings:BaseUrl"]}/api/auth/verify-email?token={encodedToken}&email={user.Email}";

                await _emailSender.SendEmailAsync(user.Email, "Account Verification",
                    $@"
                  <p>Please verify your account by clicking the link below:</p>
                  <a href='{verificationLink}'>Verify Account</a>
                  <p>This link will expire in 24 hours.</p>
              ");

                return new Result<bool>
                {
                    IsSuccess = true,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending verification email to: {Email}", email);
                return new Result<bool>
                {
                    IsSuccess = false,
                    Error = "An error occurred while sending the verification email."
                };
            }
        }

        #region Private Methods

        private async Task<string> GenerateJwtTokenAsync(AppUser user, TimeSpan tokenLifetime, string jti) // THÊM THAM SỐ JTI
        {
            var secretKey = _configuration["JWT:Secret"];
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, jti), // SỬ DỤNG JTI ĐƯỢC TRUYỀN VÀO
                new Claim("firstName", user.FirstName ?? string.Empty),
                new Claim("lastName", user.LastName ?? string.Empty),
                new Claim("fullName", user.FullName)
            };

            // Add role claim if user has a role
            if (user.Role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role.Name));
                claims.Add(new Claim("roleDisplayName", user.Role.DisplayName ?? user.Role.Name));
            }

            // Add organization and department claims
            if (user.OrganizationId.HasValue)
            {
                claims.Add(new Claim("organizationId", user.OrganizationId.Value.ToString()));
            }

            if (user.DeptId.HasValue)
            {
                claims.Add(new Claim("departmentId", user.DeptId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.Add(tokenLifetime),
                SigningCredentials = credentials,
                Issuer = _configuration["JWT:ValidIssuer"],
                Audience = _configuration["JWT:ValidAudience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private void SetJwtTokenInCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(1) // JWT hết hạn sau 1 ngày
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append("JWTToken", token, cookieOptions);
            _httpContextAccessor.HttpContext?.Session.SetString("JWTToken", token);
        }

        // Phương thức tạo Refresh Token ngẫu nhiên
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        // Phương thức lưu Refresh Token vào DB
        private async Task SaveRefreshTokenAsync(int userId, string refreshToken, string jwtId)
        {
            var newRefreshToken = new AppRefreshToken
            {
                UserId = userId,
                Token = refreshToken,
                JwtId = jwtId,
                Created = DateTimeOffset.UtcNow,
                Expires = DateTimeOffset.UtcNow.AddDays(RefreshTokenConstants.RefreshTokenLifetimeDays), // Sử dụng hằng số
                CreatedDate = DateTimeOffset.UtcNow,
                ModifiedDate = DateTimeOffset.UtcNow,
                CreatedBy = userId, // Hoặc 0 nếu không có người tạo cụ thể
                ModifiedBy = userId, // Hoặc 0
                IsDeleted = false
            };

             _refreshTokenRepository.Add(newRefreshToken);
            await _unitOfWork.SaveChangesAsync();
        }

        // Phương thức xác thực Refresh Token
        private async Task<AppRefreshToken> GetValidRefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _refreshTokenRepository.GetQuery()
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken == null)
            {
                _logger.LogWarning("Refresh token not found: {RefreshToken}", refreshToken);
                return null;
            }

            if (storedToken.IsRevoked)
            {
                _logger.LogWarning("Refresh token is revoked: {RefreshToken}", refreshToken);
                return null;
            }

            if (storedToken.IsExpired)
            {
                _logger.LogWarning("Refresh token is expired: {RefreshToken}", refreshToken);
                return null;
            }

            // Nếu token đã bị thay thế bởi một token mới, đây là dấu hiệu của việc sử dụng lại token cũ (potential attack)
            // Trong trường hợp này, bạn có thể muốn thu hồi tất cả các token liên quan đến chuỗi này để tăng cường bảo mật.
            if (!string.IsNullOrEmpty(storedToken.ReplacedByToken))
            {
                _logger.LogWarning("Refresh token already replaced: {RefreshToken}", refreshToken);
                // Bạn có thể thêm logic để thu hồi tất cả các token trong chuỗi này ở đây
                // Ví dụ: await RevokeDescendantRefreshTokens(storedToken.Token);
                return null;
            }

            return storedToken;
        }

        // Phương thức thu hồi Refresh Token
        private async Task RevokeRefreshTokenAsync(AppRefreshToken refreshToken, string reason, string replacedByToken = null)
        {
            refreshToken.Revoked = DateTimeOffset.UtcNow;
            refreshToken.ReasonRevoked = reason;
            refreshToken.ReplacedByToken = replacedByToken;
            refreshToken.ModifiedDate = DateTimeOffset.UtcNow;
            refreshToken.ModifiedBy = refreshToken.UserId; // Cập nhật người sửa đổi

            _refreshTokenRepository.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync();
        }

        // Phương thức này không còn được sử dụng trực tiếp trong RefreshTokenAsync mới
        // private async Task<AppUser> ValidateRefreshTokenAsync(string refreshToken)
        // {
        //     var handler = new JwtSecurityTokenHandler();
        //     try
        //     {
        //         var claimsPrincipal = handler.ValidateToken(refreshToken, GetTokenValidationParameters(), out var validatedToken);
        //         var userIdClaim = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);

        //         if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        //         {
        //             return await _userManager.Users
        //                 .Include(u => u.Role)
        //                 .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Invalid refresh token");
        //     }
        //     return null;
        // }

        private TokenValidationParameters GetTokenValidationParameters()
        {
            var secretKey = _configuration["JWT:Secret"];
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["JWT:ValidIssuer"],
                ValidAudience = _configuration["JWT:ValidAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        }

        #endregion
    }
}
