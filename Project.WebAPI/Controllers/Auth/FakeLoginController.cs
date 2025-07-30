//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;

//namespace Project.WebAPI.Controllers.Auth
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class FakeLoginController : ControllerBase
//    {
//        private readonly IConfiguration _configuration;

//        public FakeLoginController(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        /// <summary>
//        /// Fake login để test - Chỉ dùng trong môi trường Development
//        /// </summary>
//        /// <param name="request">Thông tin fake login</param>
//        /// <returns>JWT Token</returns>
//        [HttpPost("login")]
//        public async Task<IActionResult> FakeLogin([FromBody] FakeLoginRequest request)
//        {
//            try
//            {
//                // Chỉ cho phép trong môi trường Development
//                if (!IsDevelopmentEnvironment())
//                {
//                    return BadRequest(new { success = false, message = "Fake login chỉ khả dụng trong môi trường Development." });
//                }

//                // Danh sách user fake dựa trên migration
//                var fakeUsers = GetFakeUsers();

//                // Tìm user theo username hoặc role
//                var selectedUser = FindUser(fakeUsers, request.Username, request.Role);

//                if (selectedUser == null)
//                {
//                    return BadRequest(new
//                    {
//                        success = false,
//                        message = "User không tồn tại. Vui lòng kiểm tra username hoặc role.",
//                        availableUsers = fakeUsers.Select(u => new { u.Username, u.Role, u.Email }).ToList()
//                    });
//                }

//                // Tạo JWT token
//                var token = GenerateJwtToken(selectedUser);

//                return Ok(new
//                {
//                    success = true,
//                    message = "Fake login thành công",
//                    data = new
//                    {
//                        token,
//                        user = new
//                        {
//                            id = selectedUser.Id,
//                            username = selectedUser.Username,
//                            email = selectedUser.Email,
//                            firstName = selectedUser.FirstName,
//                            lastName = selectedUser.LastName,
//                            role = selectedUser.Role,
//                            organizationId = selectedUser.OrganizationId,
//                            departmentId = selectedUser.DepartmentId,
//                            roleId = selectedUser.RoleId
//                        },
//                        expiresAt = DateTime.UtcNow.AddHours(24)
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { success = false, message = $"Lỗi hệ thống: {ex.Message}" });
//            }
//        }

//        /// <summary>
//        /// Lấy danh sách tất cả user fake có sẵn
//        /// </summary>
//        /// <returns>Danh sách user fake</returns>
//        [HttpGet("available-users")]
//        public IActionResult GetAvailableUsers()
//        {
//            if (!IsDevelopmentEnvironment())
//            {
//                return BadRequest(new { success = false, message = "Chức năng này chỉ khả dụng trong môi trường Development." });
//            }

//            var fakeUsers = GetFakeUsers();

//            return Ok(new
//            {
//                success = true,
//                message = "Danh sách user fake có sẵn",
//                data = fakeUsers.Select(u => new
//                {
//                    id = u.Id,
//                    username = u.Username,
//                    email = u.Email,
//                    fullName = $"{u.FirstName} {u.LastName}",
//                    role = u.Role,
//                    roleDescription = u.RoleDescription,
//                    organizationId = u.OrganizationId,
//                    departmentId = u.DepartmentId,
//                    permissions = u.Permissions
//                }).ToList()
//            });
//        }

//        /// <summary>
//        /// Quick login với role cụ thể
//        /// </summary>
//        /// <param name="role">Tên role</param>
//        /// <returns>JWT Token</returns>
//        [HttpPost("quick-login/{role}")]
//        public async Task<IActionResult> QuickLoginByRole(string role)
//        {
//            if (!IsDevelopmentEnvironment())
//            {
//                return BadRequest(new { success = false, message = "Chức năng này chỉ khả dụng trong môi trường Development." });
//            }

//            var fakeUsers = GetFakeUsers();
//            var user = fakeUsers.FirstOrDefault(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));

//            if (user == null)
//            {
//                return BadRequest(new
//                {
//                    success = false,
//                    message = $"Không tìm thấy user với role '{role}'",
//                    availableRoles = fakeUsers.Select(u => u.Role).Distinct().ToList()
//                });
//            }

//            var token = GenerateJwtToken(user);

//            return Ok(new
//            {
//                success = true,
//                message = $"Quick login thành công với role {role}",
//                data = new
//                {
//                    token,
//                    user = new
//                    {
//                        id = user.Id,
//                        username = user.Username,
//                        email = user.Email,
//                        firstName = user.FirstName,
//                        lastName = user.LastName,
//                        role = user.Role,
//                        organizationId = user.OrganizationId,
//                        departmentId = user.DepartmentId
//                    },
//                    expiresAt = DateTime.UtcNow.AddHours(24)
//                }
//            });
//        }

//        #region Private Methods

//        private List<FakeUser> GetFakeUsers()
//        {
//            return new List<FakeUser>
//          {
//              // 1. Org_leader (Trưởng đơn vị)
//              new FakeUser
//              {
//                  Id = 1,
//                  Username = "org_leader",
//                  Email = "org_leader@example.com",
//                  FirstName = "Org",
//                  LastName = "Leader",
//                  Role = "Org_leader",
//                  RoleDescription = "Trưởng đơn vị",
//                  RoleId = 1,
//                  OrganizationId = 1,
//                  DepartmentId = 1,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT", "PROCESS_DOCUMENT", "SIGN_FINAL_DOCUMENT",
//                      "DELEGATE_PROCESS", "INVITE_ORGANIZATION", "ACCEPT_INVITE"
//                  }
//              },

//              // 2. Sub_org_leader (Phó trưởng đơn vị)
//              new FakeUser
//              {
//                  Id = 2,
//                  Username = "sub_org_leader",
//                  Email = "sub_org_leader@example.com",
//                  FirstName = "Sub Org",
//                  LastName = "Leader",
//                  Role = "Sub_org_leader",
//                  RoleDescription = "Phó trưởng đơn vị",
//                  RoleId = 2,
//                  OrganizationId = 1,
//                  DepartmentId = 1,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT", "PROCESS_DOCUMENT"
//                  }
//              },

//              // 3. Dept_leader (Trưởng phòng ban)
//              new FakeUser
//              {
//                  Id = 3,
//                  Username = "dept_leader",
//                  Email = "dept_leader@example.com",
//                  FirstName = "Dept",
//                  LastName = "Leader",
//                  Role = "Dept_leader",
//                  RoleDescription = "Trưởng phòng ban",
//                  RoleId = 3,
//                  OrganizationId = 1,
//                  DepartmentId = 2,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT", "PROCESS_DOCUMENT", "SIGN_DOCUMENT"
//                  }
//              },

//              // 4. Sub_dept_leader (Phó phòng ban)
//              new FakeUser
//              {
//                  Id = 4,
//                  Username = "sub_dept_leader",
//                  Email = "sub_dept_leader@example.com",
//                  FirstName = "Sub Dept",
//                  LastName = "Leader",
//                  Role = "Sub_dept_leader",
//                  RoleDescription = "Phó phòng ban",
//                  RoleId = 4,
//                  OrganizationId = 1,
//                  DepartmentId = 2,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT"
//                  }
//              },

//              // 5. Team_leader (Tổ trưởng)
//              new FakeUser
//              {
//                  Id = 5,
//                  Username = "team_leader",
//                  Email = "team_leader@example.com",
//                  FirstName = "Team",
//                  LastName = "Leader",
//                  Role = "Team_leader",
//                  RoleDescription = "Tổ trưởng",
//                  RoleId = 5,
//                  OrganizationId = 1,
//                  DepartmentId = 1,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT"
//                  }
//              },

//              // 6. Doc_handler (Chuyên viên)
//              new FakeUser
//              {
//                  Id = 6,
//                  Username = "doc_handler",
//                  Email = "doc_handler@example.com",
//                  FirstName = "Doc",
//                  LastName = "Handler",
//                  Role = "Doc_handler",
//                  RoleDescription = "Chuyên viên",
//                  RoleId = 6,
//                  OrganizationId = 1,
//                  DepartmentId = 2,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT"
//                  }
//              },

//              // 7. Doc_officer (Văn thư)
//              new FakeUser
//              {
//                  Id = 7,
//                  Username = "doc_officer",
//                  Email = "doc_officer@example.com",
//                  FirstName = "Doc",
//                  LastName = "Officer",
//                  Role = "Doc_officer",
//                  RoleDescription = "Văn thư",
//                  RoleId = 7,
//                  OrganizationId = 2,
//                  DepartmentId = 3,
//                  Permissions = new List<string>
//                  {
//                      "PUBLISH_DOCUMENT", "CREATE_DOC_BOOK", "VIEW_DOC_BOOK",
//                      "EDIT_DOC_BOOK", "WRITE_DOC_BOOK"
//                  }
//              },

//              // 8. Admin_org (Admin đơn vị)
//              new FakeUser
//              {
//                  Id = 8,
//                  Username = "admin_org",
//                  Email = "admin_org@example.com",
//                  FirstName = "Admin",
//                  LastName = "Org",
//                  Role = "Admin_org",
//                  RoleDescription = "Admin đơn vị",
//                  RoleId = 8,
//                  OrganizationId = 1,
//                  DepartmentId = 1,
//                  Permissions = new List<string>
//                  {
//                      "CREATE_DOCUMENT", "VIEW_DOCUMENT", "EDIT_DOCUMENT", "DELETE_DOCUMENT",
//                      "SUBMIT_DOCUMENT", "PROCESS_DOCUMENT", "SIGN_FINAL_DOCUMENT",
//                      "DELEGATE_PROCESS", "INVITE_ORGANIZATION", "ACCEPT_INVITE",
//                      "CREATE_WORKFLOW", "EDIT_WORKFLOW", "VIEW_WORKFLOW", "DELETE_WORKFLOW", "APPLY_WORKFLOW"
//                  }
//              }
//          };
//        }

//        private FakeUser FindUser(List<FakeUser> users, string username, string role)
//        {
//            // Nếu có username, tìm theo username
//            if (!string.IsNullOrEmpty(username))
//            {
//                return users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
//            }

//            // Nếu có role, tìm theo role
//            if (!string.IsNullOrEmpty(role))
//            {
//                return users.FirstOrDefault(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
//            }

//            // Mặc định trả về org_leader
//            return users.FirstOrDefault(u => u.Role == "Org_leader");
//        }

//        private string GenerateJwtToken(FakeUser user)
//        {
//            var jwtKey = _configuration["Jwt:Key"] ?? "your-super-secret-key-that-is-at-least-32-characters-long!";
//            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "Project.WebAPI";
//            var jwtAudience = _configuration["Jwt:Audience"] ?? "Project.Client";

//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
//            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var claims = new List<Claim>
//          {
//              new Claim("UserId", user.Id.ToString()),
//              new Claim("id", user.Id.ToString()),
//              new Claim("sub", user.Id.ToString()),
//              new Claim("username", user.Username),
//              new Claim("name", $"{user.FirstName} {user.LastName}"),
//              new Claim("email", user.Email),
//              new Claim("role", user.Role),
//              new Claim(ClaimTypes.Role, user.Role),
//              new Claim("organizationId", user.OrganizationId?.ToString() ?? ""),
//              new Claim("departmentId", user.DepartmentId?.ToString() ?? ""),
//              new Claim("roleId", user.RoleId.ToString()),
//              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
//              new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
//          };

//            // Thêm permissions vào claims
//            foreach (var permission in user.Permissions)
//            {
//                claims.Add(new Claim("permission", permission));
//            }

//            var token = new JwtSecurityToken(
//                issuer: jwtIssuer,
//                audience: jwtAudience,
//                claims: claims,
//                expires: DateTime.UtcNow.AddHours(24),
//                signingCredentials: credentials
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }

//        private bool IsDevelopmentEnvironment()
//        {
//            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
//            return environment?.Equals("Development", StringComparison.OrdinalIgnoreCase) == true;
//        }

//        #endregion
//    }

//    #region Models

//    public class FakeLoginRequest
//    {
//        public string? Username { get; set; }
//        public string? Role { get; set; }
//    }

//    public class FakeUser
//    {
//        public int Id { get; set; }
//        public string Username { get; set; } = string.Empty;
//        public string Email { get; set; } = string.Empty;
//        public string FirstName { get; set; } = string.Empty;
//        public string LastName { get; set; } = string.Empty;
//        public string Role { get; set; } = string.Empty;
//        public string RoleDescription { get; set; } = string.Empty;
//        public int RoleId { get; set; }
//        public int? OrganizationId { get; set; }
//        public int? DepartmentId { get; set; }
//        public List<string> Permissions { get; set; } = new List<string>();
//    }

//    #endregion
//}