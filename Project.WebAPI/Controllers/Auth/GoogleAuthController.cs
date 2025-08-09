using Microsoft.AspNetCore.Mvc;

namespace Project.WebAPI.Controllers.Auth
{
    [ApiController]
    [Route("google-auth")]
    public class GoogleAuthController(IConfiguration configuration) : ControllerBase
    {
        [HttpGet("login")]
        public IActionResult Login()
        {
            var clientId = configuration["Google:ClientId"];
            var redirectUri = configuration["Google:RedirectUri"];
            var scope = "https://www.googleapis.com/auth/drive.file";

            var authUrl = $"https://accounts.google.com/o/oauth2/auth" +
                          $"?client_id={clientId}" +
                          $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                          $"&response_type=code" +
                          $"&scope={Uri.EscapeDataString(scope)}" +
                          $"&access_type=offline";

            return Redirect(authUrl);
        }
        [HttpGet("callback")]
        public async Task<IActionResult> Callback(string code)
        {
            var clientId = configuration["Google:ClientId"];
            var clientSecret = configuration["Google:ClientSecret"];
            var redirectUri = configuration["Google:RedirectUri"];

            var tokenRequest = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                {"code", code},
                {"client_id", clientId},
                {"client_secret", clientSecret},
                {"redirect_uri", redirectUri},
                {"grant_type", "authorization_code"}
            })
            };

            var client = new HttpClient();
            var response = await client.SendAsync(tokenRequest);
            var json = await response.Content.ReadAsStringAsync();

            return Content(json, "application/json");
        }
    }
}
