using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.FilterModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.UserManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Search
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchDocumentController(IDocumentGoService documentGoService,
        IDocumentShareService documentShareService,
        IDocumentArriveService documentArriveService) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpGet("search-document-go")]
        public async Task<IActionResult> SearchDocuments(
            [FromQuery] DocumentGoFilterModel filter)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (filter == null)
            {
                return BadRequest(new { success = false, message = "Input value invalid" });
            }
            var result = await documentGoService.SearchDocuments(filter, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Finding success!" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("search-document-share")]
        public async Task<IActionResult> SearchDocumentShare(
            [FromQuery] DocumentShareFilterModel filter)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (filter == null)
            {
                return BadRequest(new { success = false, message = "Input value invalid" });
            }
            var result = await documentShareService.SearchDocuments(filter, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Finding success!" })
                : BadRequest(new { success = false, message = result.Error });
        }
        [HttpGet("search-document-arrive")]
        public async Task<IActionResult> SearchDocumentArrive(
            [FromQuery] DocumentArriveFilterModel filter)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            if (filter == null)
            {
                return BadRequest(new { success = false, message = "Input value invalid" });
            }
            var result = await documentArriveService.SearchDocuments(filter, UserId);
            return result.IsSuccess
                ? Ok(new { success = true, data = result.Data, count = result.Data?.Count ?? 0, message = "Finding success!" })
                : BadRequest(new { success = false, message = result.Error });

        }
        
    }
}
