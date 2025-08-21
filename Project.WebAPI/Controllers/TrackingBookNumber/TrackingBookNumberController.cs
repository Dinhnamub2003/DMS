using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Data.Enum;
using Project.Model.Model.TrackingBookNumberModel;
using Project.Service.Service.TrackingBookNumberManager;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Project.WebAPI.Controllers.TrackingBookNumber
{
	[ApiController]
	[Route("api/[controller]")]
	public class TrackingBookNumberController : ControllerBase
	{
		private readonly ITrackingBookNumberService _service;
		public TrackingBookNumberController(ITrackingBookNumberService service)
		{
			_service = service;
		}

		private int UserId
		{
			get
			{
				var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
				return int.TryParse(claim, out int id) ? id : 0;
			}
		}




		[HttpPost("reassign-min-expired/{trackingBookId}")]
		[Authorize]
		public async Task<IActionResult> ReassignMinExpired([FromRoute] int trackingBookId)
		{
			if (UserId <= 0)
			{
				return Unauthorized(new { success = false, message = "Unauthorized" });
			}
			var result = await _service.ReassignMinExpiredNumberAsync(trackingBookId, UserId);
			return result.IsSuccess
				? Ok(new { success = true, data = result.Data, message = $"Đã gán số {result.Data}" })
				: BadRequest(new { success = false, message = result.Error });
		}

		[HttpGet("check-number/{trackingBookId}/{number}")]
		[Authorize]
		public async Task<IActionResult> CheckNumberExists([FromRoute] int trackingBookId, [FromRoute] int number)
		{
			if (UserId <= 0)
			{
				return Unauthorized(new { success = false, message = "Unauthorized" });
			}
			var result = await _service.CheckNumberExistsAsync(UserId, trackingBookId, number);
			return result.IsSuccess
				? Ok(new { success = true, data = result.Data, message = result.Data ? "Số tồn tại và đang pending" : "Số không tồn tại hoặc không pending" })
				: BadRequest(new { success = false, message = result.Error });
		}
	}
}


