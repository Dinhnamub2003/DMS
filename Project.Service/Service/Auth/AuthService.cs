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
        }

        public async Task<Result<string>> LoginAsync(string username, string password)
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
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = "Invalid username or password."
                    };
                }

                // Check if user is verified
                if (!user.EmailConfirmed)
                {
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = "Please verify your email before logging in."
                    };
                }

                // Check user status
                if (user.Status == 0) // Assuming 0 = inactive
                {
                    return new Result<string>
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
                        return new Result<string>
                        {
                            IsSuccess = false,
                            Error = "Account locked due to multiple failed login attempts."
                        };
                    }

                    _logger.LogWarning("Invalid password for user: {Username}", username);
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = "Invalid username or password."
                    };
                }

                // Generate JWT Token
                var token = await GenerateJwtTokenAsync(user, TimeSpan.FromMinutes(30));

                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogError("Failed to generate JWT token for user: {Username}", username);
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = "Login failed. Please try again later."
                    };
                }

                // Set token in cookie
                SetJwtTokenInCookie(token);

                // Update last login
                user.ModifiedDate = DateTimeOffset.UtcNow;
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("User logged in successfully: {Username}", username);
                return new Result<string>
                {
                    IsSuccess = true,
                    Data = token
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {Username}", username);
                return new Result<string>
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

        public async Task<Result<string>> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var user = await ValidateRefreshTokenAsync(refreshToken);
                if (user == null)
                {
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = "Invalid refresh token."
                    };
                }

                var newToken = await GenerateJwtTokenAsync(user, TimeSpan.FromMinutes(30));
                return new Result<string>
                {
                    IsSuccess = true,
                    Data = newToken
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");
                return new Result<string>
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

                var token = await GenerateJwtTokenAsync(user, TimeSpan.FromMinutes(30));
                SetJwtTokenInCookie(token);

                return new Result<string>
                {
                    IsSuccess = true,
                    Data = token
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

        private async Task<string> GenerateJwtTokenAsync(AppUser user, TimeSpan tokenLifetime)
        {
            var secretKey = _configuration["JWT:Secret"];
            var claims = new List<Claim>
          {
              new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
              new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
              new Claim(ClaimTypes.Name, user.UserName),
              new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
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
                Expires = DateTime.UtcNow.AddMinutes(30)
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append("JWTToken", token, cookieOptions);
            _httpContextAccessor.HttpContext?.Session.SetString("JWTToken", token);
        }

        private async Task<AppUser> ValidateRefreshTokenAsync(string refreshToken)
        {
            var handler = new JwtSecurityTokenHandler();
            try
            {
                var claimsPrincipal = handler.ValidateToken(refreshToken, GetTokenValidationParameters(), out var validatedToken);
                var userIdClaim = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);

                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return await _userManager.Users
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Invalid refresh token");
            }
            return null;
        }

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