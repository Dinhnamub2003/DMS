using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.Auth; // Import IAuthService
using Microsoft.Extensions.Logging; // Import ILogger
using System.Threading.Tasks;
using Project.Model.Model.UserModel; // Giả sử bạn có các model cho Login, Register
using Project.Data.Entity; // Import AppUser
using System;

namespace Project.WebAPI.Controllers.Auth
{
    [ApiController] // Đánh dấu đây là một API controller
    [Route("api/[controller]")] // Định nghĩa route cho controller
    public class AuthController : ControllerBase // Sử dụng ControllerBase cho API controllers
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        // Inject IAuthService và ILogger vào constructor
        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        // Ví dụ: Endpoint đăng nhập
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model) // Giả sử LoginModel chứa Username và Password
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login attempt with invalid model state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Login attempt for user: {Username}", model.Username);
            var result = await _authService.LoginAsync(model.Username, model.Password);

            if (result.IsSuccess)
            {
                _logger.LogInformation("User {Username} logged in successfully.", model.Username);
                return Ok(new { Token = result.Data });
            }
            else
            {
                _logger.LogWarning("Login failed for user {Username}: {Error}", model.Username, result.Error);
                return Unauthorized(new { Message = result.Error });
            }
        }

        // Ví dụ: Endpoint đăng ký
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model) // Giả sử RegisterModel chứa thông tin đăng ký
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Registration attempt with invalid model state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Registration attempt for email: {Email}", model.Email);

            var newUser = new AppUser
            {
                UserName = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                // Các thuộc tính khác của AppUser nếu cần
            };

            var result = await _authService.RegisterAsync(newUser, model.Password);

            if (result.IsSuccess)
            {
                _logger.LogInformation("User with email {Email} registered successfully. Verification email sent.", model.Email);
                return Ok(new { Message = "Registration successful. Please check your email for verification." });
            }
            else
            {
                _logger.LogError("Registration failed for email {Email}: {Error}", model.Email, result.Error);
                return BadRequest(new { Message = result.Error });
            }
        }

        // Ví dụ: Endpoint xác thực tài khoản
        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token, [FromQuery] string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Verify email attempt with missing token or email.");
                return BadRequest(new { Message = "Token and email are required." });
            }

            _logger.LogInformation("Verifying email for: {Email}", email);
            var result = await _authService.ConfirmAccountAsync(email, token);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Email {Email} confirmed successfully.", email);
                return Ok(new { Message = "Email confirmed successfully!" });
            }
            else
            {
                _logger.LogError("Email confirmation failed for {Email}: {Error}", email, result.Error);
                return BadRequest(new { Message = result.Error });
            }
        }

        // Ví dụ: Endpoint quên mật khẩu
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model) // Giả sử ForgotPasswordModel chứa Email
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Forgot password attempt with invalid model state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Forgot password request for email: {Email}", model.Email);
            var result = await _authService.ForgotPasswordAsync(model.Email);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Password reset email sent to {Email}.", model.Email);
                return Ok(new { Message = "If your email is registered, a password reset link has been sent." });
            }
            else
            {
                _logger.LogError("Forgot password failed for email {Email}: {Error}", model.Email, result.Error);
                return StatusCode(500, new { Message = "An error occurred while processing your request." });
            }
        }

        // Ví dụ: Endpoint đặt lại mật khẩu
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model) // Giả sử ResetPasswordModel chứa Token và NewPassword
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Reset password attempt with invalid model state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Reset password attempt with token.");
            var result = await _authService.ResetPasswordAsync(model.Token, model.NewPassword);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Password reset successfully.");
                return Ok(new { Message = "Password has been reset successfully." });
            }
            else
            {
                _logger.LogError("Password reset failed: {Error}", result.Error);
                return BadRequest(new { Message = result.Error });
            }
        }

        // Bạn có thể thêm các endpoint khác tương ứng với IAuthService
    }

    // Các model ví dụ cho request body
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ForgotPasswordModel
    {
        public string Email { get; set; }
    }

    public class ResetPasswordModel
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }
}
