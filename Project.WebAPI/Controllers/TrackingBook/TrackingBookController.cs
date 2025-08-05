using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.TrackingBookManager;
using Project.Model.Model.TrackingBookModel;
using Project.Data.Enum;
using System.ComponentModel.DataAnnotations;

namespace Project.WebAPI.Controllers.TrackingBook
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingBookController : ControllerBase
    {
        private readonly ITrackingBookService _trackingBookService;

        public TrackingBookController(ITrackingBookService trackingBookService)
        {
            _trackingBookService = trackingBookService;
        }

        [HttpPost]
        public async Task<IActionResult> AddTrackingBook([FromBody] TrackingBookAddModel trackingBookAdd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _trackingBookService.AddTrackingBookAsync(trackingBookAdd);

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

        [HttpPost("{id}/restore")]
        public async Task<IActionResult> RestoreTrackingBook([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID sổ theo dõi không hợp lệ"
                });
            }

            var result = await _trackingBookService.RestoreTrackingBookAsync(id);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Khôi phục sổ theo dõi thành công"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Error
            });
        }
        [HttpPut("store-document-to-trackingbook")]
        public async Task<IActionResult> StoreDocumentToTrackingBook([FromQuery] int documentId, [FromQuery] int trackingBookId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _trackingBookService.StoreDocumentToTrackingBook(documentId,trackingBookId);
            if (result.IsSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Lưu tài liệu vào sổ theo dõi thành công",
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
    public class ChangeStatusRequest
    {
        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public TrackingBookStatus Status { get; set; }
    }
}
