using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;
using Project.Shared.Common;

namespace Project.Service.Service.Auth
{
    public interface IAuthService
    {
        Task<Result<string>> LoginAsync(string username, string password);
        Task<Result<bool>> RegisterAsync(AppUser user, string password);
        Task<Result<bool>> ConfirmAccountAsync(string email, string code);
        Task<Result<bool>> ForgotPasswordAsync(string email);
        Task<Result<bool>> ResetPasswordAsync(string token, string newPassword);
        Task<Result<bool>> LogoutAsync();
        Task<Result<string>> RefreshTokenAsync(string refreshToken);
        Task<Result<string>> LoginWithExternalProvider(string externalUserId, string userName, string email, string provider);
        Task<Result<bool>> DecodeEmailVerificationToken(string token);
        Task<Result<bool>> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<Result<bool>> ResendVerificationEmailAsync(string email);
    }
}
