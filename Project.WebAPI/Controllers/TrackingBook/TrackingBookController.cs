using Microsoft.AspNetCore.Mvc;
using Project.Data.Enum;
using Project.Model.Model.TrackingBookModel;
using Project.Service.Service.Permissons;
using Project.Service.Service.TrackingBookManager;
using Project.Shared.Common;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingBookController(ITrackingBookService trackingBookService, IPermissionService permissionService) : ControllerBase
    {
        private readonly ITrackingBookService _trackingBookService = trackingBookService;
        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
        [HttpPost("/add_incoming_trackingbook")]
        public async Task<IActionResult> AddInComingTrackingBook([FromBody] IncomingTrackingBookAddModel trackingBookAdd)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "CREATE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _trackingBookService.AddIncomingTrackingBookAsync(trackingBookAdd);
            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Thêm sổ theo dõi thành công",
                    data = result.Data
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("/add_outcoming_trackingbook")]
        public async Task<IActionResult> AddOutComingTrackingBook([FromBody] OutcomingTrackingBookAddModel trackingBookAdd)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "CREATE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _trackingBookService.AddOutcomingTrackingBookAsync(trackingBookAdd);
            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Thêm sổ theo dõi thành công",
                    data = result.Data
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrackingBookById([FromRoute] int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            var result = await _trackingBookService.GetTrackingBookByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Lấy thông tin sổ theo dõi thành công",
                    data = result.Data
                });
            }

            return NotFound(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpGet("organization/{organizationId}")]
        public async Task<IActionResult> GetTrackingBooksByOrganization(
            [FromRoute] int organizationId,
            [FromQuery] TrackingBookType? trackingBookType = null,
            [FromQuery] int[]? categories = null)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (organizationId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID tổ chức không hợp lệ"
                });
            }

            var result = await _trackingBookService.GetAllTrackingBookByOrganizationIdAsync(
                organizationId, trackingBookType, categories);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách sổ theo dõi thành công",
                    data = result.Data,
                    count = result.Data?.Count ?? 0
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("{id}/update")]
        public async Task<IActionResult> UpdateTrackingBook(
            [FromRoute] int id,
            [FromBody] TrackingBookUpdateModel trackingBookUpdate)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "EDIT_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _trackingBookService.UpdateTrackingBookAsync(id, trackingBookUpdate);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Cập nhật sổ theo dõi thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("{id}/delete")]
        public async Task<IActionResult> DeleteTrackingBook([FromRoute] int id)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "EDIT_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            var result = await _trackingBookService.DeleteTrackingBookAsync(id);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Xóa sổ theo dõi thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("{id}/status")]
        public async Task<IActionResult> ChangeTrackingBookStatus(
            [FromRoute] int id,
            [FromBody] ChangeStatusRequest request)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "EDIT_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "Bạn không có quyền thực hiện chức năng này"
                });
            }
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _trackingBookService.ChangeTrackingBookStatusAsync(id, request.Status);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Thay đổi trạng thái sổ theo dõi thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }

        //[HttpPut("store-document-to-trackingbook")]
        //public async Task<IActionResult> StoreDocumentToTrackingBook([FromQuery] int documentId, [FromQuery] int trackingBookId)
        //{
        //    if (UserId <= 0)
        //    {
        //        return Unauthorized(new { success = false, message = "Unauthorized access" });
        //    }
        //    var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
        //    if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
        //    {
        //        return StatusCode(StatusCodes.Status403Forbidden, new
        //        {
        //            success = false,
        //            message = "Bạn không có quyền thực hiện chức năng này"
        //        });
        //    }
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var result = await _trackingBookService.StoreDocumentToTrackingBook(documentId,trackingBookId);
        //    if (result.IsSuccess)
        //    {
        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Lưu tài liệu vào sổ theo dõi thành công",
        //            data = result.Data
        //        });
        //    }
        //    return BadRequest(new
        //    {
        //        success = false,
        //        message = result.Error
        //    });
        //}

        [HttpGet("{trackingBookId}/export")]
        public async Task<IActionResult> ExportTrackingBookDocuments(
            [FromRoute] int trackingBookId,
            [FromQuery][Required] int organizationId,
            [FromQuery][Required] DateTime fromDate,
            [FromQuery][Required] DateTime toDate)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            //var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOC_BOOK");
            //if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            //{
            //    return StatusCode(StatusCodes.Status403Forbidden, new
            //    {
            //        success = false,
            //        message = "Bạn không có quyền thực hiện chức năng này"
            //    });
            //}
            if (trackingBookId <= 0 || organizationId <= 0)
            {
                return BadRequest(new { success = false, message = "Tham số không hợp lệ" });
            }
            if (fromDate > toDate)
            {
                return BadRequest(new { success = false, message = "fromDate phải nhỏ hơn hoặc bằng toDate" });
            }

            var result = await _trackingBookService.ExportDocumentsToExcelAsync(trackingBookId, organizationId, fromDate, toDate);
            if (!result.IsSuccess)
            {
                return BadRequest(new { success = false, message = result.Error });
            }

            var fileName = $"trackingbook_{trackingBookId}_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
            return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("{trackingBookId}/export-outcoming")]
        public async Task<IActionResult> ExportOutcomingTrackingBookDocuments(
            [FromRoute] int trackingBookId,
            [FromQuery][Required] int organizationId,
            [FromQuery][Required] DateTime fromDate,
            [FromQuery][Required] DateTime toDate)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            
            if (trackingBookId <= 0 || organizationId <= 0)
            {
                return BadRequest(new { success = false, message = "Tham số không hợp lệ" });
            }
            if (fromDate > toDate)
            {
                return BadRequest(new { success = false, message = "fromDate phải nhỏ hơn hoặc bằng toDate" });
            }

            var result = await _trackingBookService.ExportOutcomingDocumentsToExcelAsync(trackingBookId, organizationId, fromDate, toDate);
            if (!result.IsSuccess)
            {
                return BadRequest(new { success = false, message = result.Error });
            }

            var fileName = $"SoCongVanDi_{trackingBookId}_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx";
            return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("{trackingBookId}/export-incoming")]
        public async Task<IActionResult> ExportIncomingTrackingBookDocuments(
            [FromRoute] int trackingBookId,
            [FromQuery][Required] int organizationId,
            [FromQuery][Required] DateTime fromDate,
            [FromQuery][Required] DateTime toDate)
        {
            if (UserId <= 0)
            {
                return Unauthorized(new { success = false, message = "Unauthorized access" });
            }
            
            if (trackingBookId <= 0 || organizationId <= 0)
            {
                return BadRequest(new { success = false, message = "Tham số không hợp lệ" });
            }
            if (fromDate > toDate)
            {
                return BadRequest(new { success = false, message = "fromDate phải nhỏ hơn hoặc bằng toDate" });
            }

            var result = await _trackingBookService.ExportIncomingDocumentsToExcelAsync(trackingBookId, organizationId, fromDate, toDate);
            if (!result.IsSuccess)
            {
                return BadRequest(new { success = false, message = result.Error });
            }

            var fileName = $"SoCongVanDen_{trackingBookId}_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx";
            return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
    public class ChangeStatusRequest
    {
        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public TrackingBookStatus Status { get; set; }
    }
}
