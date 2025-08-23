using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.OrganizationLink;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Project.Service.Service.OrganizationManager.OrganizationAndLink;
using Project.Service.Service.Permissons;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Organization
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Yêu cầu đăng nhập
    public class OrganizationLinkController : ControllerBase
    {
        private readonly IOrganizationLinkService _organizationLinkService;
        private readonly ILogger<OrganizationLinkController> _logger;
        private readonly IPermissionService _permissionService;
        public OrganizationLinkController(
            IOrganizationLinkService organizationLinkService,
            ILogger<OrganizationLinkController> logger, IPermissionService permissionService)
        {
            _organizationLinkService = organizationLinkService;
            _logger = logger;
            _permissionService = permissionService;
        }

        #region Organization Invitations

        /// <summary>
        /// Gửi lời mời liên kết tổ chức
        /// </summary>
        /// <param name="model">Thông tin lời mời</param>
        /// <returns>Kết quả gửi lời mời</returns>
        [HttpPost("send-invitation")]
        public async Task<IActionResult> SendInvitation([FromBody] OrganizationInvitationCreateModel model)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.Hãy đăng nhập trước");
                }


             

                var result = await _organizationLinkService.SendInvitationAsync(model, userId);


                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendInvitation endpoint");
                return StatusCode(500, "Lỗi hệ thống khi gửi lời mời.");
            }
        }





        [HttpGet("validate-token-unmark-used/{token}")]
        public async Task<IActionResult> ValidateToken(string token)
        {
            try
            {
                var tokenModel = await _organizationLinkService.ValidateInvitationTokenAsync(token);

                if (tokenModel == null)
                {
                    return BadRequest("Token không hợp lệ hoặc đã hết hạn");
                }

                return Ok(new
                {
                    tokenModel.IsValid,
                    tokenModel.InvitationId,
                    tokenModel.ExpiresAt,
                    tokenModel.HoursUntilExpiry,
                    tokenModel.OrganizationName,
                    tokenModel.SenderName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating token {Token}", token);
                return StatusCode(500, "Có lỗi xảy ra khi xác thực token");
            }
        }


        /// <summary>
        /// Phản hồi lời mời liên kết (chấp nhận/từ chối)
        /// </summary>
        /// <param name="model">Thông tin phản hồi</param>
        /// <returns>Kết quả phản hồi</returns>
        [HttpPost("invitations-AcceptOr-Reject-Mark-Used-Token/respond")]
        public async Task<IActionResult> RespondToInvitation([FromBody] OrganizationInvitationResponseModel model)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }

                

                var tokenModel = await _organizationLinkService.ValidateInvitationTokenAsync(model.Token);
                if (tokenModel == null)
                {
                    return BadRequest("Token không hợp lệ hoặc đã hết hạn");
                }



                var result = await _organizationLinkService.RespondToInvitationAsync(model, userId);





                if (result.IsSuccess)
                {

                    await _organizationLinkService.MarkTokenAsUsedAsync(model.Token, userId);

                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RespondToInvitation endpoint");
                return StatusCode(500, "Lỗi hệ thống khi phản hồi lời mời.");
            }
        }



        /// <summary>
        /// Hủy lời mời đã gửi
        /// </summary>
        /// <param name="invitationId">ID lời mời</param>
        /// <returns>Kết quả hủy lời mời</returns>
        [HttpDelete("CancelInvitation/{invitationId}")]
        public async Task<IActionResult> CancelInvitation(int invitationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }


              

                var result = await _organizationLinkService.CancelInvitationAsync(invitationId, userId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CancelInvitation endpoint");
                return StatusCode(500, "Lỗi hệ thống khi hủy lời mời.");
            }
        }

        /// <summary>
        /// Lấy danh sách lời mời của tổ chức (đã gửi và đã nhận)
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <param name="pageIndex">Trang hiện tại (mặc định: 1)</param>
        /// <param name="pageSize">Số lượng mỗi trang (mặc định: 20)</param>
        /// <returns>Danh sách lời mời</returns>
        /// 0 là lấy tất cả, 1 đã gửi, 2 là nhận 
        [HttpGet("organizations/{organizationId}/GetInvitations")]
        public async Task<IActionResult> GetInvitations(
      int organizationId,
      [FromQuery] int pageIndex = 1,
      [FromQuery] int pageSize = 20,
      [FromQuery] int invitationType = 0) // Thêm tham số invitationType tại đây
        {
            try
            {
                // Truyền tham số invitationType xuống service
                var result = await _organizationLinkService.GetInvitationsAsync(organizationId, pageIndex, pageSize, invitationType);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetInvitations endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách lời mời.");
            }
        }


        /// <summary>
        /// Lấy chi tiết lời mời
        /// </summary>
        /// <param name="invitationId">ID lời mời</param>
        /// <returns>Chi tiết lời mời</returns>
        [HttpGet("GetInvitationDetail/{invitationId}")]
        public async Task<IActionResult> GetInvitationDetail(int invitationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }


            



                var result = await _organizationLinkService.GetInvitationDetailAsync(invitationId, userId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetInvitationDetail endpoint for invitation {InvitationId}", invitationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy chi tiết lời mời.");
            }
        }

        #endregion

        #region Organization Links

        /// <summary>
        /// Lấy danh sách liên kết của tổ chức
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <param name="pageIndex">Trang hiện tại (mặc định: 1)</param>
        /// <param name="pageSize">Số lượng mỗi trang (mặc định: 20)</param>
        /// <returns>Danh sách liên kết</returns>
        [HttpGet("organizations/{organizationId}/GetOrganizationLinks")]
        public async Task<IActionResult> GetOrganizationLinks(
            int organizationId,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {




                var result = await _organizationLinkService.GetOrganizationLinksAsync(organizationId, pageIndex, pageSize);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetOrganizationLinks endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách liên kết.");
            }
        }

        /// <summary>
        /// Lấy chi tiết liên kết
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <returns>Chi tiết liên kết</returns>
        [HttpGet("GetLinkDetail/{linkId}")]
        public async Task<IActionResult> GetLinkDetail(int linkId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }


              


                var result = await _organizationLinkService.GetLinkDetailAsync(linkId, userId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetLinkDetail endpoint for link {LinkId}", linkId);
                return StatusCode(500, "Lỗi hệ thống khi lấy chi tiết liên kết.");
            }
        }

        /// <summary>
        /// Chấm dứt liên kết tổ chức
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <returns>Kết quả chấm dứt liên kết</returns>
        [HttpPut("links/{linkId}/TerminateLink")]
        public async Task<IActionResult> TerminateLink(int linkId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }


               

                var result = await _organizationLinkService.TerminateLinkAsync(linkId, userId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TerminateLink endpoint for link {LinkId}", linkId);
                return StatusCode(500, "Lỗi hệ thống khi chấm dứt liên kết.");
            }
        }

        /// <summary>
        /// Kích hoạt lại liên kết tổ chức
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <returns>Kết quả kích hoạt lại liên kết</returns>
        [HttpPut("links/{linkId}/reactivate")]
        public async Task<IActionResult> ReactivateLink(int linkId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                {
                    return Unauthorized("Không thể xác định người dùng.");
                }

                var result = await _organizationLinkService.ReactivateLinkAsync(linkId, userId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return result.StatusCode == 403 ?
                    Forbid(result.Message) :
                    BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ReactivateLink endpoint for link {LinkId}", linkId);
                return StatusCode(500, "Lỗi hệ thống khi kích hoạt lại liên kết.");
            }
        }

        #endregion

        #region Linked Organizations Endpoints
        /// <summary>
        /// Lấy danh sách tổ chức liên kết với danh sách tổ chức được chỉ định, bao gồm chi tiết phòng ban và chuyên viên.
        /// Hỗ trợ tìm kiếm theo tên phòng ban và tên chuyên viên.
        /// </summary>
        /// <param name="organizationIds">Danh sách ID của các tổ chức cần tìm kiếm.</param>
        /// <param name="departmentName">Từ khóa tìm kiếm theo tên phòng ban.</param>
        /// <param name="nameSearch">Từ khóa tìm kiếm theo tên chuyên viên.</param>
        /// <param name="limit">Số lượng tổ chức tối đa trả về.</param>
        /// <returns>Danh sách các tổ chức liên kết với chi tiết.</returns>
        [HttpGet("get-list-organizations-detailed-linked")]
        public async Task<IActionResult> GetDetailedLinkedOrganizations(
            [FromQuery] string organizationIds = "",
            [FromQuery] string departmentName = "",
            [FromQuery] string nameSearch = "",
            [FromQuery] int limit = 10)
        {
            try
            {
                // Parse organizationIds từ string thành List<int>
                var orgIdsList = new List<int>();
                if (!string.IsNullOrWhiteSpace(organizationIds))
                {
                    orgIdsList = organizationIds.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Select(id => int.TryParse(id.Trim(), out var parsedId) ? parsedId : 0)
                        .Where(id => id > 0)
                        .ToList();
                }

                if (!orgIdsList.Any())
                {
                    return BadRequest(new { success = false, message = "Vui lòng cung cấp ít nhất một organization ID hợp lệ" });
                }

                var result = await _organizationLinkService.GetDetailedLinkedOrganizationsAsync(
                    orgIdsList, departmentName, nameSearch, limit);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDetailedLinkedOrganizations endpoint for organizations {OrganizationIds}", string.Join(",", organizationIds));
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách tổ chức liên kết chi tiết.");
            }
        }

        /// <summary>
        /// Lấy danh sách tổ chức liên kết với tổ chức của mình (dạng đơn giản), không phân trang.
        /// Hỗ trợ tìm kiếm theo tên tổ chức.
        /// </summary>
        /// <param name="organizationId">ID của tổ chức hiện tại.</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm theo tên tổ chức.</param>
        /// <returns>Danh sách các tổ chức liên kết dạng đơn giản.</returns>
        [HttpGet("get-list-organizations-linked/{organizationId}")]
        public async Task<IActionResult> GetSimpleLinkedOrganizations(
            int organizationId,
            [FromQuery] string searchTerm = "") 
        {
            try
            {
                var result = await _organizationLinkService.GetSimpleLinkedOrganizationsAsync(
                    organizationId, searchTerm); 

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetSimpleLinkedOrganizations endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách tổ chức liên kết đơn giản.");
            }
        }

        /// <summary>
        /// Lấy danh sách các tổ chức chưa liên kết với tổ chức hiện tại và không phải là chính tổ chức đó.
        /// Cũng loại trừ các tổ chức có lời mời đang chờ xử lý.
        /// </summary>
        /// <param name="organizationId">ID của tổ chức hiện tại.</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm.</param>
        /// <param name="pageIndex">Trang hiện tại.</param>
        /// <param name="pageSize">Số lượng mỗi trang.</param>
        /// <returns>Danh sách các tổ chức chưa liên kết.</returns>
        [HttpGet("organizations/{organizationId}/unlinked")]
        public async Task<IActionResult> GetUnlinkedOrganizations(
            int organizationId,
            [FromQuery] string searchTerm = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var result = await _organizationLinkService.GetUnlinkedOrganizationsAsync(
                    organizationId, searchTerm, pageIndex, pageSize);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUnlinkedOrganizations endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách tổ chức chưa liên kết.");
            }
        }

        #endregion

        #region Statistics & Utilities

        /// <summary>
        /// Lấy thống kê liên kết của tổ chức
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <returns>Thống kê liên kết</returns>
        [HttpGet("organizations/{organizationId}/statistics")]
        public async Task<IActionResult> GetLinkStatistics(int organizationId)
        {
            try
            {
                var result = await _organizationLinkService.GetLinkStatisticsAsync(organizationId);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetLinkStatistics endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy thống kê liên kết.");
            }
        }

        /// <summary>
        /// Lấy danh sách tổ chức có thể liên kết
        /// </summary>
        /// <param name="organizationId">ID tổ chức hiện tại</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm</param>
        /// <param name="pageIndex">Trang hiện tại (mặc định: 1)</param>
        /// <param name="pageSize">Số lượng mỗi trang (mặc định: 20)</param>
        /// <returns>Danh sách tổ chức có thể liên kết</returns>
        [HttpGet("organizations/{organizationId}/available")]
        public async Task<IActionResult> GetAvailableOrganizations(
            int organizationId,
            [FromQuery] string searchTerm = "",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var result = await _organizationLinkService.GetAvailableOrganizationsAsync(
                    organizationId, searchTerm, pageIndex, pageSize);

                if (result.IsSuccess)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAvailableOrganizations endpoint for organization {OrganizationId}", organizationId);
                return StatusCode(500, "Lỗi hệ thống khi lấy danh sách tổ chức có thể liên kết.");
            }
        }

        /// <summary>
        /// Kiểm tra hai tổ chức đã liên kết chưa
        /// </summary>
        /// <param name="organizationId1">ID tổ chức 1</param>
        /// <param name="organizationId2">ID tổ chức 2</param>
        /// <returns>Kết quả kiểm tra</returns>
        [HttpGet("check-link")]
        public async Task<IActionResult> CheckOrganizationsLinked(
            [FromQuery] int organizationId1,
            [FromQuery] int organizationId2)
        {
            try
            {
                var isLinked = await _organizationLinkService.AreOrganizationsLinkedAsync(organizationId1, organizationId2);

                return Ok(new { IsLinked = isLinked });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CheckOrganizationsLinked endpoint");
                return StatusCode(500, "Lỗi hệ thống khi kiểm tra liên kết.");
            }
        }

        /// <summary>
        /// Cập nhật trạng thái lời mời hết hạn (Background job)
        /// </summary>
        /// <returns>Số lượng lời mời đã cập nhật</returns>
        [HttpPost("maintenance/update-expired-invitations")]
        [Authorize(Roles = "Admin")] // Chỉ admin mới được gọi
        public async Task<IActionResult> UpdateExpiredInvitations()
        {
            try
            {
                var updatedCount = await _organizationLinkService.UpdateExpiredInvitationsAsync();

                return Ok(new { UpdatedCount = updatedCount, Message = $"Đã cập nhật {updatedCount} lời mời hết hạn." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateExpiredInvitations endpoint");
                return StatusCode(500, "Lỗi hệ thống khi cập nhật lời mời hết hạn.");
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Lấy ID người dùng hiện tại từ JWT token
        /// </summary>
        /// <returns>User ID</returns>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                             User.FindFirst("UserId")?.Value ??
                             User.FindFirst("sub")?.Value;

            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        /// <summary>
        /// Lấy ID tổ chức của người dùng hiện tại
        /// </summary>
        /// <returns>Organization ID</returns>
        private int GetCurrentUserOrganizationId()
        {
            var orgIdClaim = User.FindFirst("OrganizationId")?.Value;
            return int.TryParse(orgIdClaim, out var orgId) ? orgId : 0;
        }

        #endregion
    }
}
