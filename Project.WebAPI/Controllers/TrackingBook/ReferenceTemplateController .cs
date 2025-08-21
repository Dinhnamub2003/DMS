using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.ReferenceTemplateManager;
using Project.Model.Model.ReferenceTemplateModel;
using Project.Service.Service.Permissons;
using System.Security.Claims;
using Project.Service.Service.TrackingBookNumberManager;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReferenceTemplateController(
        IReferenceTemplateService referenceTemplateService, 
        IPermissionService permissionService, ITrackingBookNumberService service) : ControllerBase
    {
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

    

        /// <summary>
        /// Sinh mẫu số ký hiệu cho document theo template được chọn
        /// </summary>
        /// <param name="documentId">ID của document</param>
        /// <param name="sequenceNumber">Số thứ tự sẽ được thay thế vào [stt]</param>
        /// <param name="templateId">ID của mẫu template muốn sử dụng</param>
        /// <returns>Kết quả sinh số thứ tự</returns>
        [HttpPost("generate-reference-number")]
        public async Task<IActionResult> GenerateReferenceNumberByDocument(
            [FromQuery] int documentId, 
            [FromQuery] int trackingBookId, 
            [FromQuery] int templateId)
        {
            // Kiểm tra authentication
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var sequenceNumber = await service.ReassignMinExpiredNumberAsync(trackingBookId, UserId);
            // Kiểm tra permission
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to generate reference number"
                });
            }

            // Validation đầu vào
            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Document ID không hợp lệ"
                });
            }

            if (sequenceNumber.Data <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Số thứ tự phải lớn hơn 0"
                });
            }

            if (templateId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Template ID không hợp lệ"
                });
            }

            try
            {
                // Gọi service để sinh số thứ tự
                var result = await referenceTemplateService.GenerateReferenceNumberByDocumentAsync(
                    documentId, 
                    sequenceNumber.Data, 
                    templateId);

                if (result.IsSuccess)
                {
                    return StatusCode(StatusCodes.Status200OK, new
                    {
                        success = true,
                        message = "Sinh số thứ tự thành công",
                        data = new
                        {

                            generatedReferenceNumber = result.Data
                        }
                    });
                }

                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = result.Error
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi sinh số thứ tự",
                    error = ex.Message
                });
            }
        }
    }
}
