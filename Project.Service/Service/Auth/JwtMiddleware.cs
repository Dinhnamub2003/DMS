using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;


public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public JwtMiddleware(RequestDelegate next, ILogger<JwtMiddleware> logger, IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            var token = GetTokenFromRequest(context);

            if (!string.IsNullOrEmpty(token))
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _configuration["JWT:ValidIssuer"],
                    ValidAudience = _configuration["JWT:ValidAudience"],
                    ClockSkew = TimeSpan.Zero
                };

                var claimsPrincipal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                context.User = claimsPrincipal;

                // Lưu vào session nếu chưa có
                var userId = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    context.Session.SetString("UserId", userId);
                }

                _logger.LogInformation("Token validated successfully");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Token validation failed: {ex.Message}");
        }

        await _next(context);
    }

    private string GetTokenFromRequest(HttpContext context)
    {
        // Thứ tự ưu tiên: Authorization Header > Cookie > Session
        string token = null;

        // 1. Check Authorization Header
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            token = authHeader.Substring("Bearer ".Length).Trim();
            _logger.LogInformation("Token found in Authorization header");
            return token;
        }

        // 2. Check Cookie
        token = context.Request.Cookies["JWTToken"];
        if (!string.IsNullOrEmpty(token))
        {
            _logger.LogInformation("Token found in Cookie");
            return token;
        }

        // 3. Check Session
        token = context.Session.GetString("JWTToken");
        if (!string.IsNullOrEmpty(token))
        {
            _logger.LogInformation("Token found in Session");
            return token;
        }

        _logger.LogWarning("No token found in any storage mechanism");
        return null;
    }
}
