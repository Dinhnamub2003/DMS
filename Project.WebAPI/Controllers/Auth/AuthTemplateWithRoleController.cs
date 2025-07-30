// Project.WebAPI/Controllers/Auth/LoginWithRoleController.cs
using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.Auth;
using System.Threading.Tasks;

namespace Project.WebAPI.Controllers.Auth
{
    [ApiController] // Thêm attribute này để tự động xử lý binding và validation
    [Route("api/auth/login-seeded")] // Đặt route chung cho controller này
    public class AuthTemplateWithRoleController : ControllerBase // Kế thừa ControllerBase thay vì Controller nếu không cần View
    {
        private readonly IAuthService _authService;

        public AuthTemplateWithRoleController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Trưởng đơn vị (Org_leader)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("org-leader")]
        [ProducesResponseType(typeof(string), 200)] // Định nghĩa kiểu trả về thành công
        [ProducesResponseType(typeof(string), 400)] // Định nghĩa kiểu trả về lỗi
        public async Task<IActionResult> LoginSeededOrgLeader()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Org_leader");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Phó trưởng đơn vị (Sub_org_leader)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("sub-org-leader")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededSubOrgLeader()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Sub_org_leader");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Trưởng phòng ban (Dept_leader)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("dept-leader")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededDeptLeader()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Dept_leader");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Phó phòng ban (Sub_dept_leader)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("sub-dept-leader")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededSubDeptLeader()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Sub_dept_leader");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Tổ trưởng (Team_leader)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("team-leader")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededTeamLeader()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Team_leader");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Chuyên viên (Doc_handler)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("doc-handler")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededDocHandler()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Doc_handler");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Văn thư (Doc_officer)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("doc-officer")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededDocOfficer()
        {
            var result = await _authService.LoginWithSeededRoleAsync("Doc_officer");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }

        /// <summary>
        /// Đăng nhập với tài khoản mẫu: Admin đơn vị (Admin_org)
        /// </summary>
        /// <returns>Bearer AccessToken nếu thành công, hoặc lỗi nếu thất bại.</returns>
        [HttpPost("admin-org")] // Đổi tên route để nhất quán
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> LoginSeededAdminOrg() // Đổi tên phương thức cho rõ ràng
        {
            var result = await _authService.LoginWithSeededRoleAsync("Admin_org");
            if (result.IsSuccess)
            {
                return Ok($"Bearer {result.Data.AccessToken}");
            }
            return BadRequest(result.Error);
        }
    }
}