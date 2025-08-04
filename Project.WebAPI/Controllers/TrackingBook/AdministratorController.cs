using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.AdministratorManager;
using Project.Model.Model.AdministratorModel;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdministratorController : ControllerBase
    {
        private readonly IAdministratorService _administratorService;

        public AdministratorController(IAdministratorService administratorService)
        {
            _administratorService = administratorService;
        }

        [HttpPost]
        public async Task<IActionResult> AddAdministrator([FromBody] AdministratorAddModel administratorAdd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Dữ liệu đầu vào không hợp lệ",
                    errors = ModelState
                });
            }

            var result = await _administratorService.AddAdministratorAsync(administratorAdd);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Thêm người kiểm duyệt thành công",
                    data = result.Data
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("{administratorId}/tracking-book/{trackingBookId}")]
        public async Task<IActionResult> DeleteAdministrator(
            [FromRoute] int administratorId,
            [FromRoute] int trackingBookId)
        {
            if (administratorId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID người kiểm duyệt không hợp lệ"
                });
            }

            if (trackingBookId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            var result = await _administratorService.DeleteAdministratorAsync(administratorId, trackingBookId);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Xóa người kiểm duyệt thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpGet("{administratorId}/tracking-books")]
        public async Task<IActionResult> GetAllTrackingBookByAdministratorId([FromRoute] int administratorId)
        {
            if (administratorId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID người kiểm duyệt không hợp lệ"
                });
            }

            var result = await _administratorService.GetAllTrackingBookByAdministratorIdAsync(administratorId);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách sổ theo dõi thành công",
                    data = result.Data
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }
    }
}
