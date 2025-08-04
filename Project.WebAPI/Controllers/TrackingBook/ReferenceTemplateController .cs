using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.ReferenceTemplateManager;
using Project.Model.Model.ReferenceTemplateModel;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReferenceTemplateController : ControllerBase
    {
        private readonly IReferenceTemplateService _referenceTemplateService;

        public ReferenceTemplateController(IReferenceTemplateService referenceTemplateService)
        {
            _referenceTemplateService = referenceTemplateService;
        }

        [HttpPut("tracking-book/{trackingBookId}")]
        public async Task<IActionResult> UpdateReferenceTemplate(
            [FromRoute] int trackingBookId,
            [FromBody] ReferenceTemplateUpdateModel referenceTemplateUpdate)
        {
            if (trackingBookId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Dữ liệu đầu vào không hợp lệ",
                    errors = ModelState
                });
            }

            var result = await _referenceTemplateService.UpdateReferenceTemplateAsync(trackingBookId, referenceTemplateUpdate);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Cập nhật mẫu tham chiếu thành công"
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
