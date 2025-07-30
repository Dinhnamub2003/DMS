//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authorization;
//using System.ComponentModel.DataAnnotations;
//using Project.Model.Model.AuthModel;
//using Project.Service.Service.Auth;

//namespace Project.WebAPI.Controllers.Auth
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ExternalAuthController : ControllerBase
//    {
//        private readonly IAuthApiService _authApiService;
//        private readonly ILogger<ExternalAuthController> _logger;
//        private readonly IConfiguration _configuration;

//        public ExternalAuthController(
//            IAuthApiService authApiService,
//            ILogger<ExternalAuthController> logger,
//            IConfiguration configuration)
//        {
//            _authApiService = authApiService;
//            _logger = logger;
//            _configuration = configuration;
//        }

//        /// <summary>
//        /// Đăng nhập thông qua Auth API external
//        /// </summary>
//        /// <param name="request">Thông tin đăng nhập</param>
//        /// <returns>Thông tin user từ Auth API</returns>
//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginRequest request)
//        {
//            try
//            {
//                // ✅ Validate request
//                if (request == null)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "Request không được để trống."
//                    });
//                }

//                if (!ModelState.IsValid)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "Dữ liệu đầu vào không hợp lệ.",
//                        errors = ModelState.Values
//                            .SelectMany(v => v.Errors)
//                            .Select(e => e.ErrorMessage)
//                            .ToList()
//                    });
//                }

//                // ✅ Validate input data
//                if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "Tên đăng nhập và mật khẩu không được để trống."
//                    });
//                }

//                // ✅ Log without sensitive data
//                _logger.LogInformation("Attempting login for user: {Username}", request.UserName);

//                var result = await _authApiService.LoginAsync(request);

//                if (result.Success)
//                {
//                    _logger.LogInformation("Login successful for user: {Username}", request.UserName);

//                    return Ok(new
//                    {
//                        success = true,
//                        message = result.Message ?? "Đăng nhập thành công",
//                        data = result.UserData,
//                        timestamp = DateTimeOffset.UtcNow
//                    });
//                }
//                else
//                {
//                    _logger.LogWarning("Login failed for user: {Username}. Reason: {Reason}",
//                        request.UserName, result.Message);

//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = result.Message ?? "Đăng nhập thất bại",
//                        timestamp = DateTimeOffset.UtcNow
//                    });
//                }
//            }
//            catch (ArgumentException ex)
//            {
//                _logger.LogWarning(ex, "Invalid argument during login for user: {Username}", request?.UserName);
//                return BadRequest(new
//                {
//                    success = false,
//                    message = "Dữ liệu đầu vào không hợp lệ.",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (UnauthorizedAccessException ex)
//            {
//                _logger.LogWarning(ex, "Unauthorized login attempt for user: {Username}", request?.UserName);
//                return Unauthorized(new
//                {
//                    success = false,
//                    message = "Thông tin đăng nhập không chính xác.",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (TimeoutException ex)
//            {
//                _logger.LogError(ex, "Timeout during login for user: {Username}", request?.UserName);
//                return StatusCode(408, new
//                {
//                    success = false,
//                    message = "Timeout khi kết nối đến Auth API. Vui lòng thử lại sau.",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Unexpected error during login for user: {Username}", request?.UserName);

//                return StatusCode(500, new
//                {
//                    success = false,
//                    message = "Có lỗi xảy ra trong quá trình đăng nhập. Vui lòng thử lại sau.",
//                    timestamp = DateTimeOffset.UtcNow
//                    // ✅ Không trả về chi tiết lỗi trong production
//#if DEBUG
//                    ,
//                    error = ex.Message
//#endif
//                });
//            }
//        }

//        /// <summary>
//        /// Test kết nối đến Auth API
//        /// </summary>
//        /// <returns>Trạng thái kết nối</returns>
//        [HttpGet("test-connection")]
//        [AllowAnonymous] // ✅ Cho phép test không cần auth
//        public async Task<IActionResult> TestConnection()
//        {
//            try
//            {
//                // ✅ Sử dụng HttpClientFactory thay vì tạo mới
//                var authApiBaseUrl = _configuration["AuthApi:BaseUrl"] ?? "http://localhost:9999";

//                using var httpClient = new HttpClient();
//                httpClient.Timeout = TimeSpan.FromSeconds(10);

//                // ✅ Test endpoint đơn giản hơn
//                var testUrl = $"{authApiBaseUrl}/api/Auth/health"; // hoặc endpoint nào đó đơn giản
//                var response = await httpClient.GetAsync(testUrl);

//                var responseContent = await response.Content.ReadAsStringAsync();

//                return Ok(new
//                {
//                    success = response.IsSuccessStatusCode,
//                    message = response.IsSuccessStatusCode
//                        ? $"Kết nối thành công đến Auth API"
//                        : $"Kết nối thất bại. Status: {response.StatusCode}",
//                    statusCode = (int)response.StatusCode,
//                    url = testUrl,
//                    timestamp = DateTimeOffset.UtcNow,
//                    responseLength = responseContent?.Length ?? 0
//                });
//            }
//            catch (HttpRequestException ex)
//            {
//                _logger.LogWarning(ex, "Network error when testing Auth API connection");
//                return Ok(new
//                {
//                    success = false,
//                    message = "Lỗi kết nối mạng đến Auth API",
//                    error = ex.Message,
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
//            {
//                _logger.LogWarning(ex, "Timeout when testing Auth API connection");
//                return Ok(new
//                {
//                    success = false,
//                    message = "Timeout khi kết nối đến Auth API",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Unexpected error when testing Auth API connection");
//                return Ok(new
//                {
//                    success = false,
//                    message = "Lỗi không mong muốn khi test kết nối",
//                    error = ex.Message,
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//        }

//        /// <summary>
//        /// Lấy thông tin user bằng cách gọi trực tiếp (demo)
//        /// </summary>
//        /// <param name="request">Login request</param>
//        /// <returns>User data</returns>
//        [HttpPost("get-user-info")]
//        public async Task<IActionResult> GetUserInfo([FromBody] LoginRequest request)
//        {
//            try
//            {
//                if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "Thông tin đăng nhập không được để trống."
//                    });
//                }

//                _logger.LogInformation("Getting user info for: {Username}", request.UserName);

//                var loginResult = await _authApiService.LoginAsync(request);

//                if (!loginResult.Success)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = loginResult.Message ?? "Không thể lấy thông tin user"
//                    });
//                }

//                // ✅ Trả về format nhất quán
//                return Ok(new
//                {
//                    success = true,
//                    message = "Lấy thông tin user thành công",
//                    data = loginResult.UserData,
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting user info for user: {Username}", request?.UserName);

//                return StatusCode(500, new
//                {
//                    success = false,
//                    message = "Có lỗi xảy ra khi lấy thông tin user.",
//                    timestamp = DateTimeOffset.UtcNow
//#if DEBUG
//                    ,
//                    error = ex.Message
//#endif
//                });
//            }
//        }

//        /// <summary>
//        /// ✅ THÊM: Sync user data manually (for admin)
//        /// </summary>
//        /// <param name="userData">User data to sync</param>
//        /// <returns>Sync result</returns>
//        [HttpPost("sync-user")]
//        [Authorize] // ✅ Chỉ admin mới được gọi
//        public async Task<IActionResult> SyncUser([FromBody] UserDataFromAuth userData)
//        {
//            try
//            {
//                if (userData == null)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "User data không được để trống."
//                    });
//                }

//                _logger.LogInformation("Manual sync user data for: {Email}", userData.Email);

//                var result = await _authApiService.SyncUserDataAsync(userData);

//                return Ok(new
//                {
//                    success = result,
//                    message = result ? "Đồng bộ user thành công" : "Đồng bộ user thất bại",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error syncing user data for: {Email}", userData?.Email);

//                return StatusCode(500, new
//                {
//                    success = false,
//                    message = "Có lỗi xảy ra khi đồng bộ user.",
//                    timestamp = DateTimeOffset.UtcNow
//                });
//            }
//        }
//    }
//}
