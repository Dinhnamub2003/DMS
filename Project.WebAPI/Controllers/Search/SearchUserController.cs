using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.FilterModel;
using Project.Service.Service.UserManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Search
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchUserController (IUserService userService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        [HttpGet("filter-user-feedback")]
        public async Task<IActionResult> FilterUserFeedback(
            [FromQuery] UserFeedbackFilterModel filter)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (filter == null)
            {
                return BadRequest(new { success = false, message = "Input value invalid" });
            }
            var result = await userService.FilterUserSendFeedback(filter);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Finding success!" })
                : BadRequest(new { success = false, message = result.Error });
        }
    }
}
