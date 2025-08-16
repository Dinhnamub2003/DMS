using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.OrganizationLink;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel;
using Project.Model.Model.OrganizationModel.OrganizationModel;

namespace Project.Service.Service.OrganizationManager.OrganizationAndLink
{
    public interface IOrganizationLinkService
    {
        #region Organization Invitations
        /// <summary>
        /// Gửi lời mời liên kết tổ chức
        /// </summary>
        /// <param name="model">Thông tin lời mời</param>
        /// <param name="senderUserId">ID người gửi</param>
        /// <returns>Kết quả thao tác</returns>
        Task<ResponseModel> SendInvitationAsync(OrganizationInvitationCreateModel model, int senderUserId);

        /// <summary>
        /// Phản hồi lời mời liên kết (chấp nhận/từ chối)
        /// </summary>
        /// <param name="model">Thông tin phản hồi</param>
        /// <param name="userId">ID người phản hồi</param>
        /// <returns>Kết quả thao tác</returns>
        Task<ResponseModel> RespondToInvitationAsync(OrganizationInvitationResponseModel model, int userId);

        /// <summary>
        /// Hủy lời mời đã gửi
        /// </summary>
        /// <param name="invitationId">ID lời mời</param>
        /// <param name="userId">ID người hủy</param>
        /// <returns>Kết quả thao tác</returns>
        Task<ResponseModel> CancelInvitationAsync(int invitationId, int userId);

        /// <summary>
        /// Lấy danh sách lời mời của tổ chức
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <param name="pageIndex">Trang hiện tại</param>
        /// <param name="pageSize">Số lượng mỗi trang</param>
        /// <returns>Danh sách lời mời</returns>
        Task<ResponseModel<OrganizationInvitationListModel>> GetInvitationsAsync(int organizationId, int pageIndex = 1, int pageSize = 20, int invitationType = 0);
        /// <summary>
        /// Lấy chi tiết lời mời
        /// </summary>
        /// <param name="invitationId">ID lời mời</param>
        /// <param name="userId">ID người dùng</param>
        /// <returns>Chi tiết lời mời</returns>
        Task<ResponseModel<OrganizationInvitationViewModel>> GetInvitationDetailAsync(int invitationId, int userId);

        /// <summary>
        /// Kiểm tra và cập nhật trạng thái lời mời hết hạn
        /// </summary>
        /// <returns>Số lượng lời mời được cập nhật</returns>
        Task<int> UpdateExpiredInvitationsAsync();
        #endregion

        #region Organization Links
        /// <summary>
        /// Lấy danh sách liên kết của tổ chức
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <param name="pageIndex">Trang hiện tại</param>
        /// <param name="pageSize">Số lượng mỗi trang</param>
        /// <returns>Danh sách liên kết</returns>
        Task<ResponseModel<List<OrganizationLinkViewModel>>> GetOrganizationLinksAsync(int organizationId, int pageIndex = 1, int pageSize = 20);

        /// <summary>
        /// Lấy chi tiết liên kết
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <param name="userId">ID người dùng</param>
        /// <returns>Chi tiết liên kết</returns>
        Task<ResponseModel<OrganizationLinkViewModel>> GetLinkDetailAsync(int linkId, int userId);

        /// <summary>
        /// Chấm dứt liên kết tổ chức
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <param name="userId">ID người thực hiện</param>
        /// <returns>Kết quả thao tác</returns>
        Task<ResponseModel> TerminateLinkAsync(int linkId, int userId);

        /// <summary>
        /// Kích hoạt lại liên kết tổ chức
        /// </summary>
        /// <param name="linkId">ID liên kết</param>
        /// <param name="userId">ID người thực hiện</param>
        /// <returns>Kết quả thao tác</returns>
        Task<ResponseModel> ReactivateLinkAsync(int linkId, int userId);
        #endregion

        #region Statistics & Reports
        /// <summary>
        /// Lấy thống kê liên kết tổ chức
        /// </summary>
        /// <param name="organizationId">ID tổ chức</param>
        /// <returns>Thống kê liên kết</returns>
        Task<ResponseModel<OrganizationLinkStatisticsModel>> GetLinkStatisticsAsync(int organizationId);

        /// <summary>
        /// Kiểm tra xem hai tổ chức có liên kết không
        /// </summary>
        /// <param name="organizationId1">ID tổ chức 1</param>
        /// <param name="organizationId2">ID tổ chức 2</param>
        /// <returns>True nếu có liên kết</returns>
        Task<bool> AreOrganizationsLinkedAsync(int organizationId1, int organizationId2);

        /// <summary>
        /// Lấy danh sách tổ chức có thể liên kết
        /// </summary>
        /// <param name="organizationId">ID tổ chức hiện tại</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm</param>
        /// <param name="pageIndex">Trang hiện tại</param>
        /// <param name="pageSize">Số lượng mỗi trang</param>
        /// <returns>Danh sách tổ chức</returns>
        Task<ResponseModel<List<OrganizationViewModel>>> GetAvailableOrganizationsAsync(int organizationId, string searchTerm = "", int pageIndex = 1, int pageSize = 20);
        #endregion

        #region Utilities
        /// <summary>
        /// Tạo token xác thực cho lời mời
        /// </summary>
        /// <param name="invitationId">ID lời mời</param>
        /// <param name="userId">ID người dùng</param>
        /// <returns>Token xác thực</returns>
        Task<string> GenerateInvitationTokenAsync(int invitationId, int userId);

        /// <summary>
        /// Xác thực token lời mời
        /// </summary>
        /// <param name="token">Token cần xác thực</param>
        /// <returns>Thông tin token nếu hợp lệ</returns>
        Task<InvitationTokenModel> ValidateInvitationTokenAsync(string token);

        /// <summary>
        /// Gửi email thông báo lời mời
        /// </summary>
        /// <param name="invitation">Thông tin lời mời</param>
        /// <returns>Kết quả gửi email</returns>
        Task<bool> SendInvitationEmailAsync(OrganizationInvitationViewModel invitation, string token);

        /// <summary>
        /// Gửi email thông báo phản hồi lời mời
        /// </summary>
        /// <param name="invitation">Thông tin lời mời</param>
        /// <param name="action">Hành động phản hồi</param>
        /// <returns>Kết quả gửi email</returns>
        Task<bool> SendInvitationResponseEmailAsync(OrganizationInvitationViewModel invitation, InvitationAction action);

        Task<bool> MarkTokenAsUsedAsync(string token, int userId);


        Task<int> CleanupExpiredTokensAsync();

        #endregion


        #region Linked Organizations
        /// <summary>
        /// Lấy danh sách tổ chức liên kết với tổ chức của mình, bao gồm chi tiết phòng ban và chuyên viên.
        /// Hỗ trợ tìm kiếm theo tên tổ chức, tên phòng ban hoặc tên chuyên viên.
        /// </summary>
        /// <param name="organizationId">ID của tổ chức hiện tại.</param>
        /// <param name="organizationSearchTerm">Từ khóa tìm kiếm theo tên tổ chức.</param>
        /// <param name="departmentSearchTerm">Từ khóa tìm kiếm theo tên phòng ban.</param>
        /// <param name="roleSearchTerm">Từ khóa tìm kiếm theo tên đầy đủ, username, hoặc tên hiển thị vai trò của chuyên viên.</param>
        /// <param name="pageIndex">Trang hiện tại.</param>
        /// <param name="pageSize">Số lượng mỗi trang.</param>
        /// <returns>Danh sách các tổ chức liên kết với chi tiết.</returns>
      Task<ResponseModel<List<LinkedOrganizationDetailModel>>> GetDetailedLinkedOrganizationsAsync(
         int organizationId,
         string organizationSearchTerm = "", // Tham số tìm kiếm theo tên tổ chức
         List<int> departmentIds = null,    // Tham số tìm kiếm theo danh sách ID phòng ban
         string roleSearchTerm = "",          // Tham số tìm kiếm theo Fullname + Username + RoleDisplayName
         int pageIndex = 1,
         int pageSize = 20);



        /// <summary>
        /// Lấy danh sách tổ chức liên kết với tổ chức của mình (dạng đơn giản).
        /// Hỗ trợ tìm kiếm theo tên tổ chức.
        /// </summary>
        /// <param name="organizationId">ID của tổ chức hiện tại.</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm (tên tổ chức).</param>
        /// <param name="pageIndex">Trang hiện tại.</param>
        /// <param name="pageSize">Số lượng mỗi trang.</param>
        /// <returns>Danh sách các tổ chức liên kết.</returns>
        Task<ResponseModel<List<SimpleOrganizationViewModel>>> GetSimpleLinkedOrganizationsAsync(int organizationId, string searchTerm = "");
        /// <summary>
        /// Lấy danh sách các tổ chức chưa liên kết với tổ chức hiện tại và không phải là chính tổ chức đó.
        /// Cũng loại trừ các tổ chức có lời mời đang chờ xử lý.
        /// </summary>
        /// <param name="organizationId">ID của tổ chức hiện tại.</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm.</param>
        /// <param name="pageIndex">Trang hiện tại.</param>
        /// <param name="pageSize">Số lượng mỗi trang.</param>
        /// <returns>Danh sách các tổ chức có thể liên kết.</returns>
        Task<ResponseModel<List<SimpleOrganizationViewModel>>> GetUnlinkedOrganizationsAsync(int organizationId, string searchTerm = "", int pageIndex = 1, int pageSize = 20);


        #endregion

    }

}
