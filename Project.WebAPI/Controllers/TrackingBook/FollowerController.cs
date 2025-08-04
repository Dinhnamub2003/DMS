using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.FollowerManager;
using Project.Model.Model.FollowerModel;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class FollowerController : ControllerBase
    {
        private readonly IFollowerService _followerService;

        public FollowerController(IFollowerService followerService)
        {
            _followerService = followerService;
        }

        [HttpPost]
        public async Task<IActionResult> AddFollower([FromBody] FollowerAddModel followerAdd)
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

            var result = await _followerService.AddFollowerAsync(followerAdd);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Thêm người theo dõi thành công",
                    data = result.Data
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("{followerId}/tracking-book/{trackingBookId}")]
        public async Task<IActionResult> DeleteFollower(
            [FromRoute] int followerId,
            [FromRoute] int trackingBookId)
        {
            if (followerId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID người theo dõi không hợp lệ"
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

            var result = await _followerService.DeleteFollowerAsync(followerId, trackingBookId);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Xóa người theo dõi thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpGet("{followerId}/tracking-books")]
        public async Task<IActionResult> GetAllTrackingBookByFollowerId([FromRoute] int followerId)
        {
            if (followerId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID người theo dõi không hợp lệ"
                });
            }

            var result = await _followerService.GetAllTrackingBookByFollowerIdAsync(followerId);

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
