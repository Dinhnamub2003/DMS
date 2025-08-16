using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.OrganizationLink;
using Project.Model.Model.OrganizationModel.OrganizationInvitationModel;
using Project.Model.Model.OrganizationModel.OrganizationModel;
using Project.Service.Service.Email;
using Project.Service.Service.Notifications;
using Project.Service.Service.Permissons;
using System.Security.Cryptography;
using System.Text;
using Azure;
using CloudinaryDotNet.Core;
using Project.Service.Service.Email.TemplateService;
using Project.Model.Model.EmailModel;
using Project.Common.Helper;

namespace Project.Service.Service.OrganizationManager.OrganizationAndLink
{
    public class OrganizationLinkService : IOrganizationLinkService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OrganizationLinkService> _logger;
        private readonly IEmailSender _emailSender;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IConfiguration _configuration;
        private readonly IEmailTemplateService _emailTemplateService;


        // Permission IDs theo yêu cầu
        private const int INVITE_ORGANIZATION_PERMISSION_ID = 21;
        private const int ACCEPT_INVITE_PERMISSION_ID = 22;
        private const string INVITE_ORGANIZATION_CODE = "INVITE_ORGANIZATION";
        private const string ACCEPT_INVITE_CODE = "ACCEPT_INVITE";

        public OrganizationLinkService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<OrganizationLinkService> logger,
            IEmailSender emailSender,
            INotificationService notificationService,
            IPermissionService permissionService,
            IConfiguration configuration, IEmailTemplateService emailTemplateService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _emailSender = emailSender;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _configuration = configuration;
            _emailTemplateService = emailTemplateService;
        }






        #region Organization Invitations


        public async Task<ResponseModel> SendInvitationAsync(OrganizationInvitationCreateModel model, int senderUserId)
        {
            try
            {
                _logger.LogInformation("User {UserId} attempting to send invitation to organization {OrgId}",
                    senderUserId, model.ReceiverOrganizationId);

                // 1. Kiểm tra quyền INVITE_ORGANIZATION của người gửi
                var hasInvitePermission = await _permissionService.HasPermissionAsync(senderUserId, INVITE_ORGANIZATION_CODE);
                if (!hasInvitePermission.IsSuccess || !hasInvitePermission.Data)
                {
                    _logger.LogWarning("User {UserId} does not have INVITE_ORGANIZATION permission", senderUserId);
                    return ResponseModel.Error("Bạn không có quyền gửi lời mời liên kết tổ chức.", 403);
                }

                // 2. Lấy thông tin người gửi và tổ chức
                var senderUser = await GetUserWithOrganizationAsync(senderUserId);
                if (senderUser == null || senderUser.OrganizationId == null)
                {
                    _logger.LogWarning("Sender user {UserId} not found or not belong to any organization", senderUserId);
                    return ResponseModel.Error("Không tìm thấy thông tin người gửi hoặc bạn chưa thuộc tổ chức nào.");
                } 

                // 3. Kiểm tra tổ chức đích tới
                var receiverOrganization = await _unitOfWork.OrganizationRepository.GetByIdAsync(model.ReceiverOrganizationId);
                if (receiverOrganization == null || receiverOrganization.IsDeleted)
                {
                    _logger.LogWarning("Receiver organization {OrgId} not found", model.ReceiverOrganizationId);
                    return ResponseModel.Error("Không tìm thấy tổ chức đích.");
                }

                // 4. Kiểm tra không thể mời chính tổ chức của mình
                if (senderUser.OrganizationId == model.ReceiverOrganizationId)
                {
                    _logger.LogWarning("User {UserId} trying to invite own organization", senderUserId);
                    return ResponseModel.Error("Không thể gửi lời mời cho chính tổ chức của bạn.");
                }

                // 5. Kiểm tra đã có liên kết hoặc lời mời pending
                var existingLink = await AreOrganizationsLinkedAsync(senderUser.OrganizationId.Value, model.ReceiverOrganizationId);
                if (existingLink)
                {
                    _logger.LogWarning("Organizations {Org1} and {Org2} are already linked",
                        senderUser.OrganizationId.Value, model.ReceiverOrganizationId);
                    return ResponseModel.Error("Hai tổ chức đã có liên kết với nhau.");
                }

                var existingInvitation = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .AnyAsync(oi => oi.SenderOrganizationId == senderUser.OrganizationId.Value &&
                                   oi.ReceiverOrganizationId == model.ReceiverOrganizationId &&
                                   oi.Status == InvitationStatus.Pending &&
                                   oi.ExpiryDate > DateTimeOffset.UtcNow &&
                                   !oi.IsDeleted);

                if (existingInvitation)
                {
                    _logger.LogWarning("Pending invitation already exists between organizations {Org1} and {Org2}",
                        senderUser.OrganizationId.Value, model.ReceiverOrganizationId);
                    return ResponseModel.Error("Đã có lời mời đang chờ phản hồi giữa hai tổ chức.");
                }

                // 6. Tạo lời mời
                var invitation = new OrganizationInvitation
                {
                    SenderOrganizationId = senderUser.OrganizationId.Value,
                    ReceiverOrganizationId = model.ReceiverOrganizationId,
                    SenderUserId = senderUserId,
                    InvitationDate = DateTimeOffset.UtcNow,
                    ExpiryDate = DateTimeOffset.UtcNow.AddDays(model.ExpiryDays),
                    Status = InvitationStatus.Pending,
                    Message = model.Message,
                    CreatedDate = DateTimeOffset.UtcNow,
                    CreatedBy = senderUserId,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    ModifiedBy = senderUserId,
                    IsDeleted = false
                };

                _unitOfWork.OrganizationInvitationRepository.Add(invitation);
                await _unitOfWork.SaveChangesAsync();

                // 7. Tạo token xác thực
                var token = await GenerateInvitationTokenAsync(invitation.Id, senderUserId);

                // 8. Lấy danh sách người có quyền ACCEPT_INVITE trong tổ chức đích
                var recipientUsers = await GetUsersWithPermissionInOrganizationAsync(
                    model.ReceiverOrganizationId, ACCEPT_INVITE_CODE);

                if (!recipientUsers.Any())
                {
                    _logger.LogWarning("No users with ACCEPT_INVITE permission found in organization {OrgId}",
                        model.ReceiverOrganizationId);
                    return ResponseModel.Error("Không tìm thấy người có quyền chấp nhận lời mời trong tổ chức đích.");
                }

                // 9. Gửi email và thông báo
                var invitationViewModel = await MapToInvitationViewModelAsync(invitation);
                var emailSent = await SendInvitationEmailAsync(invitationViewModel, token);

                // 10. Tạo thông báo cho từng người có quyền
                foreach (var user in recipientUsers)
                {
                    await _notificationService.CreateNotificationAsync(
                        user.Id,
                        "OrganizationInvitationReceived",
                        $"Tổ chức '{senderUser.Organization.Name}' đã gửi lời mời liên kết đến tổ chức của bạn.",
                        senderUserId,
                        invitation.Id,
                        "OrganizationInvitation",
                        $"{_configuration["App:BaseUrl"]}/organization-invitations/{invitation.Id}?token={token}"
                    );
                }

                _logger.LogInformation("Invitation {InvitationId} sent successfully from organization {SenderOrg} to {ReceiverOrg} by user {UserId}",
                    invitation.Id, senderUser.OrganizationId.Value, model.ReceiverOrganizationId, senderUserId);

                return ResponseModel.Success("Lời mời liên kết đã được gửi thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending organization invitation from user {UserId} to organization {OrgId}",
                    senderUserId, model.ReceiverOrganizationId);
                return ResponseModel.Error($"Lỗi khi gửi lời mời: {ex.Message}");
            }
        }



        public async Task<ResponseModel> RespondToInvitationAsync(OrganizationInvitationResponseModel model, int userId)
        {
            try
            {
                _logger.LogInformation("User {UserId} attempting to respond to invitation {InvitationId} with action {Action}",
                    userId, model.InvitationId, model.Action);

                // 1. Kiểm tra lời mời tồn tại
                var invitation = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Include(oi => oi.SenderOrganization)
                    .Include(oi => oi.ReceiverOrganization)
                    .Include(oi => oi.SenderUser)
                    .FirstOrDefaultAsync(oi => oi.Id == model.InvitationId && !oi.IsDeleted);

                if (invitation == null)
                {
                    _logger.LogWarning("Invitation {InvitationId} not found", model.InvitationId);
                    return ResponseModel.Error("Không tìm thấy lời mời.");
                }

                // 2. Kiểm tra trạng thái và thời hạn
                if (invitation.Status != InvitationStatus.Pending)
                {
                    _logger.LogWarning("Invitation {InvitationId} is not in pending status: {Status}",
                        model.InvitationId, invitation.Status);
                    return ResponseModel.Error("Lời mời đã được xử lý trước đó.");
                }

                if (invitation.ExpiryDate <= DateTimeOffset.UtcNow)
                {
                    _logger.LogWarning("Invitation {InvitationId} has expired", model.InvitationId);
                    return ResponseModel.Error("Lời mời đã hết hạn.");
                }

                // 3. Kiểm tra user thuộc tổ chức đích và có quyền ACCEPT_INVITE
                // Giả định GetUserWithOrganizationAsync là một phương thức có sẵn
                var user = await GetUserWithOrganizationAsync(userId);
                if (user == null || user.OrganizationId != invitation.ReceiverOrganizationId)
                {
                    _logger.LogWarning("User {UserId} does not belong to receiver organization {OrgId}",
                        userId, invitation.ReceiverOrganizationId);
                    return ResponseModel.Error("Bạn không thuộc tổ chức được mời.");
                }

                var hasAcceptPermission = await _permissionService.HasPermissionAsync(userId, ACCEPT_INVITE_CODE);
                if (!hasAcceptPermission.IsSuccess || !hasAcceptPermission.Data)
                {
                    _logger.LogWarning("User {UserId} does not have ACCEPT_INVITE permission", userId);
                    return ResponseModel.Error("Bạn không có quyền chấp nhận lời mời liên kết.", 403);
                }

                // 4. Cập nhật trạng thái lời mời
                invitation.Status = model.Action == InvitationAction.Accept ?
                    InvitationStatus.Accepted : InvitationStatus.Rejected;
                invitation.ReceiverUserId = userId;
                invitation.AcceptanceDate = DateTimeOffset.UtcNow;
                invitation.ModifiedDate = DateTimeOffset.UtcNow;
                invitation.ModifiedBy = userId;

                // 5. Nếu chấp nhận, tạo liên kết tổ chức
                if (model.Action == InvitationAction.Accept)
                {
                    var organizationLink = new OrganizationLink
                    {
                        Organization1Id = invitation.SenderOrganizationId,
                        Organization2Id = invitation.ReceiverOrganizationId,
                        LinkDate = DateTimeOffset.UtcNow,
                        Status = LinkStatus.Active,
                        CreatedDate = DateTimeOffset.UtcNow,
                        CreatedBy = userId,
                        ModifiedDate = DateTimeOffset.UtcNow,
                        ModifiedBy = userId,
                        IsDeleted = false
                    };

                    _unitOfWork.OrganizationLinkRepository.Add(organizationLink);

                    _logger.LogInformation("Organization link created between {Org1} and {Org2}",
                        invitation.SenderOrganizationId, invitation.ReceiverOrganizationId);
                }

                _unitOfWork.OrganizationInvitationRepository.Update(invitation);
                await _unitOfWork.SaveChangesAsync();

                // 6. Gửi thông báo cho người gửi lời mời
                var actionText = model.Action == InvitationAction.Accept ? "chấp nhận" : "từ chối";
                var message = $"Tổ chức '{invitation.ReceiverOrganization.Name}' đã {actionText} lời mời liên kết của bạn.";

                await _notificationService.CreateNotificationAsync(
                    invitation.SenderUserId,
                    $"OrganizationInvitation{model.Action}", // Ví dụ: OrganizationInvitationAccepted, OrganizationInvitationRejected
                    message,
                    userId, // Người thực hiện hành động
                    invitation.Id,
                    "OrganizationInvitation",
                    $"{_configuration["App:BaseUrl"]}/organization-links"
                );

                // 7. Gửi email phản hồi
                // Giả định MapToInvitationViewModelAsync là một phương thức có sẵn
                var invitationViewModel = await MapToInvitationViewModelAsync(invitation);
                await SendInvitationResponseEmailAsync(invitationViewModel, model.Action);

                _logger.LogInformation("Invitation {InvitationId} {Action} by user {UserId}",
                    model.InvitationId, model.Action, userId);

                return ResponseModel.Success($"Đã {actionText} lời mời liên kết thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error responding to invitation {InvitationId} by user {UserId}",
                    model.InvitationId, userId);
                return ResponseModel.Error($"Lỗi khi phản hồi lời mời: {ex.Message}");
            }
        }



        public async Task<ResponseModel> CancelInvitationAsync(int invitationId, int userId)
        {
            try
            {
                _logger.LogInformation("User {UserId} attempting to cancel invitation {InvitationId}",
                    userId, invitationId);

                var invitation = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Include(oi => oi.ReceiverOrganization)
                    .FirstOrDefaultAsync(oi => oi.Id == invitationId && !oi.IsDeleted);

                if (invitation == null)
                {
                    return ResponseModel.Error("Không tìm thấy lời mời.");
                }

                if (invitation.SenderUserId != userId)
                {
                    _logger.LogWarning("User {UserId} trying to cancel invitation {InvitationId} not sent by them",
                        userId, invitationId);
                    return ResponseModel.Error("Bạn chỉ có thể hủy lời mời do mình gửi.", 403);
                }

                if (invitation.Status != InvitationStatus.Pending)
                {
                    return ResponseModel.Error("Chỉ có thể hủy lời mời đang chờ phản hồi.Lời mời đã " + invitation.Status);
                }

                invitation.Status = InvitationStatus.Cancelled;
                invitation.ModifiedDate = DateTimeOffset.UtcNow;
                invitation.ModifiedBy = userId;

                _unitOfWork.OrganizationInvitationRepository.Update(invitation);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Invitation {InvitationId} cancelled by user {UserId}",
                    invitationId, userId);

                return ResponseModel.Success("Đã hủy lời mời thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling invitation {InvitationId} by user {UserId}",
                    invitationId, userId);
                return ResponseModel.Error($"Lỗi khi hủy lời mời: {ex.Message}");
            }
        }


        public async Task<ResponseModel<OrganizationInvitationListModel>> GetInvitationsAsync(int organizationId, int pageIndex = 1, int pageSize = 20, int invitationType = 0)
        {
            try
            {
                var skip = (pageIndex - 1) * pageSize;

                List<OrganizationInvitation> sentInvitations = new List<OrganizationInvitation>();
                List<OrganizationInvitation> receivedInvitations = new List<OrganizationInvitation>();

                long totalSent = 0;
                long totalReceived = 0;
                long pendingSent = 0;
                long pendingReceived = 0;

                // Lọc theo invitationType
                if (invitationType == 0 || invitationType == 1) // Lấy tất cả hoặc chỉ lời mời đã gửi
                {
                    sentInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .Include(oi => oi.ReceiverOrganization)
                        .Include(oi => oi.SenderUser)
                        .Include(oi => oi.ReceiverUser)
                        .Where(oi => oi.SenderOrganizationId == organizationId && !oi.IsDeleted)
                        .OrderByDescending(oi => oi.InvitationDate)
                        .Skip(skip)
                        .Take(pageSize)
                        .ToListAsync();

                    totalSent = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .CountAsync(oi => oi.SenderOrganizationId == organizationId && !oi.IsDeleted);
                    pendingSent = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .CountAsync(oi => oi.SenderOrganizationId == organizationId &&
                                         oi.Status == InvitationStatus.Pending && !oi.IsDeleted);
                }

                if (invitationType == 0 || invitationType == 2) // Lấy tất cả hoặc chỉ lời mời đã nhận
                {
                    receivedInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .Include(oi => oi.SenderOrganization)
                        .Include(oi => oi.SenderUser)
                        .Include(oi => oi.ReceiverUser)
                        .Where(oi => oi.ReceiverOrganizationId == organizationId && !oi.IsDeleted)
                        .OrderByDescending(oi => oi.InvitationDate)
                        .Skip(skip)
                        .Take(pageSize)
                        .ToListAsync();

                    totalReceived = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .CountAsync(oi => oi.ReceiverOrganizationId == organizationId && !oi.IsDeleted);
                    pendingReceived = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                        .CountAsync(oi => oi.ReceiverOrganizationId == organizationId &&
                                         oi.Status == InvitationStatus.Pending && !oi.IsDeleted);
                }

                var result = new OrganizationInvitationListModel
                {
                    SentInvitations = await MapToInvitationViewModelsAsync(sentInvitations),
                    ReceivedInvitations = await MapToInvitationViewModelsAsync(receivedInvitations),
                    TotalSent = (int)totalSent,
                    TotalReceived = (int)totalReceived,
                    PendingSent = (int)pendingSent,
                    PendingReceived = (int)pendingReceived
                };

                return ResponseModel<OrganizationInvitationListModel>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting invitations for organization {OrgId}", organizationId);
                return ResponseModel<OrganizationInvitationListModel>.Error($"Lỗi khi lấy danh sách lời mời: {ex.Message}");
            }
        }


        //public async Task<ResponseModel<OrganizationInvitationListModel>> GetInvitationsAsync(int organizationId, int pageIndex = 1, int pageSize = 20)
        //{
        //    try
        //    {
        //        var skip = (pageIndex - 1) * pageSize;

        //        // Lời mời đã gửi
        //        var sentInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //            .Include(oi => oi.ReceiverOrganization)
        //            .Include(oi => oi.SenderUser)
        //            .Include(oi => oi.ReceiverUser)
        //            .Where(oi => oi.SenderOrganizationId == organizationId && !oi.IsDeleted)
        //            .OrderByDescending(oi => oi.InvitationDate)
        //            .Skip(skip)
        //            .Take(pageSize)
        //            .ToListAsync();

        //        // Lời mời đã nhận
        //        var receivedInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //            .Include(oi => oi.SenderOrganization)
        //            .Include(oi => oi.SenderUser)
        //            .Include(oi => oi.ReceiverUser)
        //            .Where(oi => oi.ReceiverOrganizationId == organizationId && !oi.IsDeleted)
        //            .OrderByDescending(oi => oi.InvitationDate)
        //            .Skip(skip)
        //            .Take(pageSize)
        //            .ToListAsync();

        //        var result = new OrganizationInvitationListModel
        //        {
        //            SentInvitations = await MapToInvitationViewModelsAsync(sentInvitations),
        //            ReceivedInvitations = await MapToInvitationViewModelsAsync(receivedInvitations),
        //            TotalSent = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //                .CountAsync(oi => oi.SenderOrganizationId == organizationId && !oi.IsDeleted),
        //            TotalReceived = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //                .CountAsync(oi => oi.ReceiverOrganizationId == organizationId && !oi.IsDeleted),
        //            PendingSent = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //                .CountAsync(oi => oi.SenderOrganizationId == organizationId &&
        //                                 oi.Status == InvitationStatus.Pending && !oi.IsDeleted),
        //            PendingReceived = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
        //                .CountAsync(oi => oi.ReceiverOrganizationId == organizationId &&
        //                                 oi.Status == InvitationStatus.Pending && !oi.IsDeleted)
        //        };

        //        return ResponseModel<OrganizationInvitationListModel>.Success(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error getting invitations for organization {OrgId}", organizationId);
        //        return ResponseModel<OrganizationInvitationListModel>.Error($"Lỗi khi lấy danh sách lời mời: {ex.Message}");
        //    }
        //}

        public async Task<ResponseModel<OrganizationInvitationViewModel>> GetInvitationDetailAsync(int invitationId, int userId)
        {
            try
            {
                var invitation = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Include(oi => oi.SenderOrganization)
                    .Include(oi => oi.ReceiverOrganization)
                    .Include(oi => oi.SenderUser)
                    .Include(oi => oi.ReceiverUser)
                    .FirstOrDefaultAsync(oi => oi.Id == invitationId && !oi.IsDeleted);

                if (invitation == null)
                {
                    return ResponseModel<OrganizationInvitationViewModel>.Error("Không tìm thấy lời mời.");
                }

                // Kiểm tra quyền xem
                var user = await GetUserWithOrganizationAsync(userId);
                if (user?.OrganizationId != invitation.SenderOrganizationId &&
                    user?.OrganizationId != invitation.ReceiverOrganizationId)
                {
                    return ResponseModel<OrganizationInvitationViewModel>.Error("Bạn không có quyền xem lời mời này.", 403);
                }

                var viewModel = await MapToInvitationViewModelAsync(invitation);
                return ResponseModel<OrganizationInvitationViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting invitation detail {InvitationId} for user {UserId}",
                    invitationId, userId);
                return ResponseModel<OrganizationInvitationViewModel>.Error($"Lỗi khi lấy chi tiết lời mời: {ex.Message}");
            }
        }

        public async Task<int> UpdateExpiredInvitationsAsync()
        {
            try
            {
                var expiredInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Where(oi => oi.Status == InvitationStatus.Pending &&
                                oi.ExpiryDate <= DateTimeOffset.UtcNow &&
                                !oi.IsDeleted)
                    .ToListAsync();

                foreach (var invitation in expiredInvitations)
                {
                    invitation.Status = InvitationStatus.Expired;
                    invitation.ModifiedDate = DateTimeOffset.UtcNow;
                }

                if (expiredInvitations.Any())
                {
                    _unitOfWork.OrganizationInvitationRepository.UpdateRange(expiredInvitations);
                    await _unitOfWork.SaveChangesAsync();
                }

                _logger.LogInformation("Updated {Count} expired invitations", expiredInvitations.Count);
                return expiredInvitations.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating expired invitations");
                return 0;
            }
        }

        #endregion













        #region Organization Links

        public async Task<ResponseModel<List<OrganizationLinkViewModel>>> GetOrganizationLinksAsync(int organizationId, int pageIndex = 1, int pageSize = 20)
        {
            try
            {
                var skip = (pageIndex - 1) * pageSize;

                var links = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Include(ol => ol.Organization1)
                    .Include(ol => ol.Organization2)
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                !ol.IsDeleted)
                    .OrderByDescending(ol => ol.LinkDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var viewModels = links.Select(link => new OrganizationLinkViewModel
                {
                    Id = link.Id,
                    Organization1Id = link.Organization1Id,
                    Organization1Name = link.Organization1.Name,
                    Organization2Id = link.Organization2Id,
                    Organization2Name = link.Organization2.Name,
                    LinkDate = link.LinkDate,
                    Status = link.Status,
                    StatusText = GetLinkStatusText(link.Status),
                    TerminatedDate = link.Status == LinkStatus.Terminated ? link.ModifiedDate : null
                }).ToList();

                return ResponseModel<List<OrganizationLinkViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization links for organization {OrgId}", organizationId);
                return ResponseModel<List<OrganizationLinkViewModel>>.Error($"Lỗi khi lấy danh sách liên kết: {ex.Message}");
            }
        }

        public async Task<ResponseModel<OrganizationLinkViewModel>> GetLinkDetailAsync(int linkId, int userId)
        {
            try
            {
                var link = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Include(ol => ol.Organization1)
                    .Include(ol => ol.Organization2)
                    .FirstOrDefaultAsync(ol => ol.Id == linkId && !ol.IsDeleted);

                if (link == null)
                {
                    return ResponseModel<OrganizationLinkViewModel>.Error("Không tìm thấy liên kết.");
                }

                // Kiểm tra quyền xem
                var user = await GetUserWithOrganizationAsync(userId);
                if (user?.OrganizationId != link.Organization1Id &&
                    user?.OrganizationId != link.Organization2Id)
                {
                    return ResponseModel<OrganizationLinkViewModel>.Error("Bạn không có quyền xem liên kết này.", 403);
                }

                var viewModel = new OrganizationLinkViewModel
                {
                    Id = link.Id,
                    Organization1Id = link.Organization1Id,
                    Organization1Name = link.Organization1.Name,
                    Organization2Id = link.Organization2Id,
                    Organization2Name = link.Organization2.Name,
                    LinkDate = link.LinkDate,
                    Status = link.Status,
                    StatusText = GetLinkStatusText(link.Status),
                    TerminatedDate = link.Status == LinkStatus.Terminated ? link.ModifiedDate : null
                };

                return ResponseModel<OrganizationLinkViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting link detail {LinkId} for user {UserId}", linkId, userId);
                return ResponseModel<OrganizationLinkViewModel>.Error($"Lỗi khi lấy chi tiết liên kết: {ex.Message}");
            }
        }

        public async Task<ResponseModel> TerminateLinkAsync(int linkId, int userId)
        {
            try
            {
                _logger.LogInformation("User {UserId} attempting to terminate link {LinkId}", userId, linkId);

                var link = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Include(ol => ol.Organization1)
                    .Include(ol => ol.Organization2)
                    .FirstOrDefaultAsync(ol => ol.Id == linkId && !ol.IsDeleted);

                if (link == null)
                {
                    return ResponseModel.Error("Không tìm thấy liên kết.");
                }

                if (link.Status != LinkStatus.Active)
                {
                    return ResponseModel.Error("Chỉ có thể chấm dứt liên kết đang hoạt động. Link này hiện tại đang " + link.Status);
                }

                // Kiểm tra quyền
                var user = await GetUserWithOrganizationAsync(userId);
                if (user?.OrganizationId != link.Organization1Id &&
                    user?.OrganizationId != link.Organization2Id)
                {
                    return ResponseModel.Error("Bạn không có quyền chấm dứt liên kết này.", 403);
                }

                // Kiểm tra quyền INVITE_ORGANIZATION (người có quyền mời cũng có quyền chấm dứt)
                var hasPermission = await _permissionService.HasPermissionAsync(userId, INVITE_ORGANIZATION_CODE);
                if (!hasPermission.IsSuccess || !hasPermission.Data)
                {
                    return ResponseModel.Error("Bạn không có quyền chấm dứt liên kết tổ chức.", 403);
                }

                link.Status = LinkStatus.Terminated;
                link.ModifiedDate = DateTimeOffset.UtcNow;
                link.TerminatedDate = DateTimeOffset.UtcNow;
                link.ModifiedBy = userId;

                _unitOfWork.OrganizationLinkRepository.Update(link);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Link {LinkId} terminated by user {UserId}", linkId, userId);

                return ResponseModel.Success("Đã chấm dứt liên kết thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error terminating link {LinkId} by user {UserId}", linkId, userId);
                return ResponseModel.Error($"Lỗi khi chấm dứt liên kết: {ex.Message}");
            }
        }

        public async Task<ResponseModel> ReactivateLinkAsync(int linkId, int userId)
        {
            try
            {
                _logger.LogInformation("User {UserId} attempting to reactivate link {LinkId}", userId, linkId);

                var link = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Include(ol => ol.Organization1)
                    .Include(ol => ol.Organization2)
                    .FirstOrDefaultAsync(ol => ol.Id == linkId && !ol.IsDeleted);

                if (link == null)
                {
                    return ResponseModel.Error("Không tìm thấy liên kết.");
                }

                if (link.Status != LinkStatus.Inactive && link.Status != LinkStatus.Terminated)
                {
                    return ResponseModel.Error("Chỉ có thể kích hoạt lại liên kết đã bị chấm dứt hoặc không hoạt động.Link hiện tại đang ở trạng thái " + link.Status);
                }

                // Kiểm tra quyền
                var user = await GetUserWithOrganizationAsync(userId);
                if (user?.OrganizationId != link.Organization1Id &&
                    user?.OrganizationId != link.Organization2Id)
                {
                    return ResponseModel.Error("Bạn không có quyền kích hoạt lại liên kết này.", 403);
                }

                // Kiểm tra quyền INVITE_ORGANIZATION
                var hasPermission = await _permissionService.HasPermissionAsync(userId, INVITE_ORGANIZATION_CODE);
                if (!hasPermission.IsSuccess || !hasPermission.Data)
                {
                    return ResponseModel.Error("Bạn không có quyền kích hoạt lại liên kết tổ chức.", 403);
                }

                link.Status = LinkStatus.Active;
                link.ModifiedDate = DateTimeOffset.UtcNow;
                link.TerminatedDate = null;
                link.ModifiedBy = userId;

                _unitOfWork.OrganizationLinkRepository.Update(link);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Link {LinkId} reactivated by user {UserId}", linkId, userId);

                return ResponseModel.Success("Đã kích hoạt lại liên kết thành công.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating link {LinkId} by user {UserId}", linkId, userId);
                return ResponseModel.Error($"Lỗi khi kích hoạt lại liên kết: {ex.Message}");
            }
        }

        #endregion

        #region Statistics & Reports

        public async Task<ResponseModel<OrganizationLinkStatisticsModel>> GetLinkStatisticsAsync(int organizationId)
        {
            try
            {
                var statistics = new OrganizationLinkStatisticsModel();

                // Thống kê liên kết
                var links = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Include(ol => ol.Organization1)
                    .Include(ol => ol.Organization2)
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                !ol.IsDeleted)
                    .ToListAsync();

                statistics.TotalActiveLinks = links.Count(l => l.Status == LinkStatus.Active);
                statistics.TotalInactiveLinks = links.Count(l => l.Status == LinkStatus.Inactive);
                statistics.TotalTerminatedLinks = links.Count(l => l.Status == LinkStatus.Terminated);

                // Thống kê lời mời
                var invitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Where(oi => (oi.SenderOrganizationId == organizationId || oi.ReceiverOrganizationId == organizationId) &&
                                !oi.IsDeleted)
                    .ToListAsync();

                statistics.PendingInvitations = invitations.Count(i => i.Status == InvitationStatus.Pending);
                statistics.AcceptedInvitations = invitations.Count(i => i.Status == InvitationStatus.Accepted);
                statistics.RejectedInvitations = invitations.Count(i => i.Status == InvitationStatus.Rejected);
                statistics.ExpiredInvitations = invitations.Count(i => i.Status == InvitationStatus.Expired);

                // Liên kết gần đây
                statistics.RecentLinks = links
                    .OrderByDescending(l => l.LinkDate)
                    .Take(5)
                    .Select(link => new OrganizationLinkViewModel
                    {
                        Id = link.Id,
                        Organization1Id = link.Organization1Id,
                        Organization1Name = link.Organization1.Name,
                        Organization2Id = link.Organization2Id,
                        Organization2Name = link.Organization2.Name,
                        LinkDate = link.LinkDate,
                        Status = link.Status,
                        StatusText = GetLinkStatusText(link.Status)
                    }).ToList();

                // Lời mời gần đây
                var recentInvitations = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Include(oi => oi.SenderOrganization)
                    .Include(oi => oi.ReceiverOrganization)
                    .Include(oi => oi.SenderUser)
                    .Include(oi => oi.ReceiverUser)
                    .Where(oi => (oi.SenderOrganizationId == organizationId || oi.ReceiverOrganizationId == organizationId) &&
                                !oi.IsDeleted)
                    .OrderByDescending(oi => oi.InvitationDate)
                    .Take(5)
                    .ToListAsync();

                statistics.RecentInvitations = await MapToInvitationViewModelsAsync(recentInvitations);

                return ResponseModel<OrganizationLinkStatisticsModel>.Success(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting link statistics for organization {OrgId}", organizationId);
                return ResponseModel<OrganizationLinkStatisticsModel>.Error($"Lỗi khi lấy thống kê liên kết: {ex.Message}");
            }
        }

        public async Task<bool> AreOrganizationsLinkedAsync(int organizationId1, int organizationId2)
        {
            try
            {
                return await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .AnyAsync(ol => (ol.Organization1Id == organizationId1 && ol.Organization2Id == organizationId2 ||
                                    ol.Organization1Id == organizationId2 && ol.Organization2Id == organizationId1) &&
                                   ol.Status == LinkStatus.Active &&
                                   !ol.IsDeleted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if organizations {Org1} and {Org2} are linked",
                    organizationId1, organizationId2);
                return false;
            }
        }

        public async Task<ResponseModel<List<OrganizationViewModel>>> GetAvailableOrganizationsAsync(int organizationId, string searchTerm = "", int pageIndex = 1, int pageSize = 20)
        {
            try
            {
                var skip = (pageIndex - 1) * pageSize;

                // Lấy danh sách ID tổ chức đã liên kết
                var linkedOrganizationIds = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                ol.Status == LinkStatus.Active &&
                                !ol.IsDeleted)
                    .Select(ol => ol.Organization1Id == organizationId ? ol.Organization2Id : ol.Organization1Id)
                    .ToListAsync();

                // Lấy danh sách ID tổ chức có lời mời pending
                var pendingInvitationOrgIds = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Where(oi => (oi.SenderOrganizationId == organizationId || oi.ReceiverOrganizationId == organizationId) &&
                                oi.Status == InvitationStatus.Pending &&
                                oi.ExpiryDate > DateTimeOffset.UtcNow &&
                                !oi.IsDeleted)
                    .Select(oi => oi.SenderOrganizationId == organizationId ? oi.ReceiverOrganizationId : oi.SenderOrganizationId)
                    .ToListAsync();

                var excludedIds = linkedOrganizationIds.Union(pendingInvitationOrgIds).Union(new[] { organizationId }).ToList();

                var query = _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => !excludedIds.Contains(o.Id) && !o.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(o => o.Name.Contains(searchTerm) ||
                                           o.Description.Contains(searchTerm) ||
                                           o.Name.Contains(searchTerm));
                }

                var organizations = await query
                    .OrderBy(o => o.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var viewModels = organizations.Select(org => new OrganizationViewModel
                {
                    Id = org.Id,
                    Name = org.Name,
                    Description = org.Description,
                    //Email = org.Email,
                    Email = "huhu",

                    //Phone = org.Phone,
                    Phone = "0000000000000",

                    // Address = org.,
                    IsActive = org.Status == 1, // Assuming 1 is active status
                    CreatedDate = org.CreatedDate,
                    IsLinked = false,
                    HasPendingInvitation = false
                }).ToList();

                return ResponseModel<List<OrganizationViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available organizations for organization {OrgId}", organizationId);
                return ResponseModel<List<OrganizationViewModel>>.Error($"Lỗi khi lấy danh sách tổ chức có thể liên kết: {ex.Message}");
            }
        }

        #endregion

        #region Utilities
        public async Task<string> GenerateInvitationTokenAsync(int invitationId, int userId)
        {
            try
            {
                // Tạo token duy nhất
                var tokenData = $"{invitationId}:{userId}:{DateTimeOffset.UtcNow.Ticks}:{Guid.NewGuid()}";
                var key = _configuration["Security:InvitationTokenKey"] ?? "DefaultInvitationKey2024TruongcunHunter";

                using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
                {
                    var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(tokenData));
                    var token = Convert.ToBase64String(hash).Replace("+", "-").Replace("/", "_").Replace("=", "");

                    // Lưu token vào database
                    var invitationToken = new InvitationToken
                    {
                        Token = token,
                        InvitationId = invitationId,
                        SenderUserId = userId,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(7), // Token có hiệu lực 7 ngày
                        IsUsed = false,
                        InvitationType = "OrganizationLink"
                    };

                    _unitOfWork.InvitationTokenRepository.Add(invitationToken);
                    await _unitOfWork.SaveChangesAsync();

                    _logger.LogInformation("Generated invitation token for invitation {InvitationId}", invitationId);
                    return token;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating invitation token for invitation {InvitationId}", invitationId);
                return string.Empty;
            }
        }

        public async Task<InvitationTokenModel> ValidateInvitationTokenAsync(string token)
        {
            try
            {
                var invitationToken = await _unitOfWork.InvitationTokenRepository.GetQuery()
                    .Include(it => it.OrganizationInvitation)
                    .FirstOrDefaultAsync(it => it.Token == token && !it.IsUsed);

                if (invitationToken == null)
                {
                    _logger.LogWarning("Token {Token} not found or already used", token);
                    return null;
                }

                if (invitationToken.ExpiresAt <= DateTime.UtcNow)
                {
                    _logger.LogWarning("Token {Token} has expired", token);
                    return null;
                }

                // Kiểm tra invitation còn valid không
                if (invitationToken.OrganizationInvitation == null ||
                    invitationToken.OrganizationInvitation.Status != InvitationStatus.Pending ||
                    invitationToken.OrganizationInvitation.ExpiryDate <= DateTimeOffset.UtcNow)
                {
                    _logger.LogWarning("Associated invitation for token {Token} is no longer valid", token);
                    return null;
                }

                return new InvitationTokenModel
                {
                    Token = invitationToken.Token,
                    InvitationId = invitationToken.InvitationId,
                    SenderUserId = invitationToken.SenderUserId,
                    CreatedAt = invitationToken.CreatedAt,
                    ExpiresAt = invitationToken.ExpiresAt,
                    IsUsed = invitationToken.IsUsed,
                    UsedAt = invitationToken.UsedAt,
                    UsedBy = invitationToken.UsedBy,
                    InvitationType = invitationToken.InvitationType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating invitation token {Token}", token);
                return null;
            }
        }

        public async Task<bool> MarkTokenAsUsedAsync(string token, int userId)
        {
            try
            {
                var invitationToken = await _unitOfWork.InvitationTokenRepository.GetQuery()
                    .FirstOrDefaultAsync(it => it.Token == token && !it.IsUsed);

                if (invitationToken == null)
                {
                    return false;
                }

                invitationToken.IsUsed = true;
                invitationToken.UsedAt = DateTime.UtcNow;
                invitationToken.UsedBy = userId;

                _unitOfWork.InvitationTokenRepository.Update(invitationToken);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Token {Token} marked as used by user {UserId}", token, userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking token as used {Token}", token);
                return false;
            }
        }

        public async Task<int> CleanupExpiredTokensAsync()
        {
            try
            {
                var expiredTokens = await _unitOfWork.InvitationTokenRepository.GetQuery()
                    .Where(it => it.ExpiresAt <= DateTime.UtcNow && !it.IsUsed)
                    .ToListAsync();

                if (expiredTokens.Any())
                {
                    _unitOfWork.InvitationTokenRepository.DeleteRange(expiredTokens);
                    await _unitOfWork.SaveChangesAsync();
                }

                _logger.LogInformation("Cleaned up {Count} expired tokens", expiredTokens.Count);
                return expiredTokens.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired tokens");
                return 0;
            }
        }






        public async Task<bool> SendInvitationEmailAsync(OrganizationInvitationViewModel invitation, string token)
        {
            try
            {
                var invitationUrl = $"{_configuration["App:BaseUrl"]}/organization-invitations/{invitation.Id}?token={token}";

                // Chuẩn bị phần lời nhắn có điều kiện
                var messageSection = !string.IsNullOrEmpty(invitation.Message) ?
                    $"<p><strong>Lời nhắn:</strong> {invitation.Message}</p>" : "";

                // **Sử dụng trực tiếp GetTemplateByKeywordAsync để lấy thông tin template chi tiết**
                var templateDetailsResponse = await _emailTemplateService.GetTemplateByKeywordAsync("ORG_INVITATION_EMAIL");
                if (!templateDetailsResponse.IsSuccess || templateDetailsResponse.Data == null)
                {
                    _logger.LogError("Failed to retrieve email template 'ORG_INVITATION_EMAIL'. Error: {Error}", templateDetailsResponse.Message);
                    return false;
                }
                var templateDetails = templateDetailsResponse.Data; // Đây là một EmailTemplateDto đã chứa AvailablePlaceholders

                // Lấy danh sách người có quyền ACCEPT_INVITE trong tổ chức đích
                var recipientUsers = await GetUsersWithPermissionInOrganizationAsync(
                    invitation.ReceiverOrganizationId, ACCEPT_INVITE_CODE);

                foreach (var user in recipientUsers)
                {
                    // Các tham số bổ sung không có trong ViewModel hoặc là giá trị tính toán
                    var additionalParams = new Dictionary<string, object>
            {
                { "MessageSection", messageSection },
                { "InvitationUrl", invitationUrl },
                { "RecipientEmail", user.Email } // Email của người nhận cụ thể trong vòng lặp
            };

                    // **Sử dụng EmailTemplateParameterBuilder để tạo Parameters một cách linh hoạt**
                    var parameters = EmailTemplateParameterBuilder.BuildParameters(
                        invitation,
                        templateDetails.AvailablePlaceholders, // Truyền List<PlaceholderInfo> từ DTO
                        additionalParams
                    );

                    var emailRequest = new EmailRequestDto
                    {
                        TemplateKeyword = "ORG_INVITATION_EMAIL",
                        Parameters = parameters,
                        OverrideToList = user.Email // Ghi đè địa chỉ người nhận chính xác
                    };

                    var response = await _emailTemplateService.SendEmailAsync(emailRequest);

                    if (!response.IsSuccess)
                    {
                        _logger.LogError("Failed to queue invitation email for user {UserEmail}. Error: {Error}",
                            user.Email, response.Message);
                        // Bạn có thể chọn trả về false ở đây hoặc tiếp tục gửi cho các người dùng khác
                        // và chỉ ghi log lỗi. Tùy thuộc vào yêu cầu nghiệp vụ.
                    }
                }

                _logger.LogInformation("Invitation email requests queued for invitation {InvitationId} to {Count} recipients",
                    invitation.Id, recipientUsers.Count);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending invitation email for invitation {InvitationId}", invitation.Id);
                return false;
            }
        }




        public async Task<bool> SendInvitationResponseEmailAsync(OrganizationInvitationViewModel invitation, InvitationAction action)
        {
            try
            {
                // 1. Chuẩn bị các giá trị động cho template
                var actionText = action == InvitationAction.Accept ? "chấp nhận" : "từ chối";
                var statusMessage = action == InvitationAction.Accept ?
                    "<p style='color: green;'>🎉 Chúc mừng! Hai tổ chức đã được liên kết thành công.</p>" :
                    "<p style='color: red;'>Rất tiếc, lời mời liên kết đã bị từ chối.</p>";

                // 2. Lấy thông tin template từ EmailTemplateService
                const string templateKeyword = "ORG_INVITATION_RESPONSE_EMAIL"; // Sử dụng keyword của template đã tạo
                var templateDetailsResponse = await _emailTemplateService.GetTemplateByKeywordAsync(templateKeyword);

                if (!templateDetailsResponse.IsSuccess || templateDetailsResponse.Data == null)
                {
                    _logger.LogError("Failed to retrieve email template '{TemplateKeyword}'. Error: {Error}",
                        templateKeyword, templateDetailsResponse.Message);
                    return false; // Không thể gửi email nếu không có template
                }
                var templateDetails = templateDetailsResponse.Data; // Đây là EmailTemplateDto đã chứa AvailablePlaceholders

                // 3. Chuẩn bị các tham số bổ sung không có trực tiếp trong ViewModel
                // hoặc các giá trị cần được tính toán/định dạng đặc biệt.
                var additionalParameters = new Dictionary<string, object>
                {
                    { "ActionText", actionText },
                    { "ResponseDate", invitation.AcceptanceDate?.ToString("dd/MM/yyyy HH:mm") ?? DateTimeOffset.UtcNow.ToString("dd/MM/yyyy HH:mm") },
                    { "StatusMessage", statusMessage },
                    // "SenderEmail" không cần thêm vào đây vì nó sẽ được lấy từ ViewModel nếu là thuộc tính,
                    // hoặc chỉ dùng để OverrideToList.
                    // Nếu ReceiverUserName và ReceiverUserEmail không phải là thuộc tính của ViewModel
                    // thì bạn cần thêm chúng vào đây. Giả định chúng có trong ViewModel hoặc được truyền vào.
                    { "ResponderUserName", invitation.ReceiverUserName },
                    { "ResponderUserEmail", invitation.ReceiverUserEmail }
                };

                // 4. Sử dụng EmailTemplateParameterBuilder để xây dựng dictionary các tham số
                var parameters = EmailTemplateParameterBuilder.BuildParameters(
                    invitation, // ViewModel chứa thông tin lời mời
                    templateDetails.AvailablePlaceholders, // Danh sách placeholders từ template
                    additionalParameters // Các tham số bổ sung
                );

                // 5. Tạo yêu cầu email
                var emailRequest = new EmailRequestDto
                {
                    TemplateKeyword = templateKeyword,
                    Parameters = parameters,
                    OverrideToList = invitation.SenderUserEmail // Ghi đè địa chỉ người nhận chính xác (người gửi lời mời ban đầu)
                };

                // 6. Gửi yêu cầu email vào hàng đợi
                var response = await _emailTemplateService.SendEmailAsync(emailRequest);

                if (!response.IsSuccess)
                {
                    _logger.LogError("Failed to queue invitation response email for invitation {InvitationId}. Error: {Error}",
                        invitation.Id, response.Message);
                    return false;
                }

                _logger.LogInformation("Response email request queued for invitation {InvitationId} with action {Action}",
                    invitation.Id, action);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending response email for invitation {InvitationId}", invitation.Id);
                return false;
            }
        }



        #endregion

            #region Private Helper Methods

        private async Task<AppUser> GetUserWithOrganizationAsync(int userId)
        {
            return await _unitOfWork.AppUserRepository.GetQuery()
                .Include(u => u.Organization)
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        }

        private async Task<List<AppUser>> GetUsersWithPermissionInOrganizationAsync(int organizationId, string permissionCode)
        {
            // Lấy danh sách user trong tổ chức có quyền cụ thể
            var usersInOrg = await _unitOfWork.AppUserRepository.GetQuery()
                .Include(u => u.Role)
                .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                .ToListAsync();

            var usersWithPermission = new List<AppUser>();

            foreach (var user in usersInOrg)
            {
                var hasPermission = await _permissionService.HasPermissionAsync(user.Id, permissionCode);
                if (hasPermission.IsSuccess && hasPermission.Data)
                {
                    usersWithPermission.Add(user);
                }
            }

            return usersWithPermission;
        }

        private async Task<OrganizationInvitationViewModel> MapToInvitationViewModelAsync(OrganizationInvitation invitation)
        {
            return new OrganizationInvitationViewModel
            {
                Id = invitation.Id,
                SenderOrganizationId = invitation.SenderOrganizationId,
                SenderOrganizationName = invitation.SenderOrganization?.Name ?? "",
                ReceiverOrganizationId = invitation.ReceiverOrganizationId,
                ReceiverOrganizationName = invitation.ReceiverOrganization?.Name ?? "",
                SenderUserId = invitation.SenderUserId,
                SenderUserName = $"{invitation.SenderUser?.FirstName} {invitation.SenderUser?.LastName}",
                SenderUserEmail = invitation.SenderUser?.Email ?? "",
                ReceiverUserId = invitation.ReceiverUserId,
                ReceiverUserName = invitation.ReceiverUser != null ?
                    $"{invitation.ReceiverUser.FirstName} {invitation.ReceiverUser.LastName}" : "",
                ReceiverUserEmail = invitation.ReceiverUser?.Email ?? "",
                InvitationDate = invitation.InvitationDate,
                ExpiryDate = invitation.ExpiryDate,
                Status = invitation.Status,
                StatusText = GetInvitationStatusText(invitation.Status),
                ExpiryDurationValue = $"{(int)(invitation.ExpiryDate - invitation.InvitationDate).TotalDays} ngày",
                AcceptanceDate = invitation.AcceptanceDate,
                Message = invitation.Message,
                IsCheck = invitation.ReceiverUserId.HasValue
            };
        }

        private async Task<List<OrganizationInvitationViewModel>> MapToInvitationViewModelsAsync(List<OrganizationInvitation> invitations)
        {
            var viewModels = new List<OrganizationInvitationViewModel>();
            foreach (var invitation in invitations)
            {
                viewModels.Add(await MapToInvitationViewModelAsync(invitation));
            }
            return viewModels;
        }

        private string GetInvitationStatusText(InvitationStatus status)
        {
            return status switch
            {
                InvitationStatus.Pending => "Chờ phản hồi",
                InvitationStatus.Accepted => "Đã chấp nhận",
                InvitationStatus.Rejected => "Đã từ chối",
                InvitationStatus.Expired => "Đã hết hạn",
                InvitationStatus.Cancelled => "Đã hủy",
                _ => "Không xác định"
            };
        }

        private string GetLinkStatusText(LinkStatus status)
        {
            return status switch
            {
                LinkStatus.Active => "Đang hoạt động",
                LinkStatus.Inactive => "Không hoạt động",
                LinkStatus.Terminated => "Đã chấm dứt",
                _ => "Không xác định"
            };
        }





        #endregion







        #region Linked Organizations Implementation

        /// <summary>
        /// Lấy danh sách tổ chức liên kết với tổ chức của mình, bao gồm chi tiết phòng ban và chuyên viên.
        /// Hỗ trợ tìm kiếm theo tên tổ chức, tên phòng ban hoặc tên chuyên viên.
        /// </summary>






        public async Task<ResponseModel<List<LinkedOrganizationDetailModel>>> GetDetailedLinkedOrganizationsAsync(
            int organizationId,
            string organizationSearchTerm = "", // Tham số tìm kiếm theo tên tổ chức
            List<int> departmentIds = null,    // Tham số tìm kiếm theo danh sách ID phòng ban
            string roleSearchTerm = "",          // Tham số tìm kiếm theo Fullname + Username + RoleDisplayName
            int pageIndex = 1,
            int pageSize = 20)
        {

            //VU XUAN TRUONG ĐÃ SỬA  MERGE VÀO NHÉ

            try
            {
                var skip = (pageIndex - 1) * pageSize;

                // Lấy danh sách ID của các tổ chức đã liên kết (tổ chức khác với organizationId)
                var linkedOrgIds = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                 ol.Status == LinkStatus.Active &&
                                 !ol.IsDeleted)
                    .Select(ol => ol.Organization1Id == organizationId ? ol.Organization2Id : ol.Organization1Id)
                    .ToListAsync();

                if (!linkedOrgIds.Any())
                {
                    return ResponseModel<List<LinkedOrganizationDetailModel>>.Success(new List<LinkedOrganizationDetailModel>());
                }

                // Lấy thông tin chi tiết của các tổ chức liên kết
                var linkedOrganizationsQuery = _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => linkedOrgIds.Contains(o.Id) && !o.IsDeleted);

                // Áp dụng tìm kiếm theo tên tổ chức (nếu có organizationSearchTerm) - KHÔNG PHÂN BIỆT HOA THƯỜNG
                if (!string.IsNullOrWhiteSpace(organizationSearchTerm))
                {
                    var lowerSearchTerm = organizationSearchTerm.ToLower();
                    linkedOrganizationsQuery = linkedOrganizationsQuery.Where(o => o.Name.ToLower().Contains(lowerSearchTerm));
                }

                var linkedOrganizations = await linkedOrganizationsQuery
                    .OrderBy(o => o.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                var resultList = new List<LinkedOrganizationDetailModel>();

                foreach (var org in linkedOrganizations)
                {
                    var orgDetailModel = new LinkedOrganizationDetailModel
                    {
                        Id = org.Id,
                        Name = org.Name,
                        Departments = new List<DepartmentDetailModel>()
                    };

                    // Lấy các phòng ban của tổ chức này
                    var departmentsQuery = _unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => d.OrganizationId == org.Id && !d.IsDeleted);

                    // Áp dụng tìm kiếm theo danh sách ID phòng ban (nếu có departmentIds)
                    if (departmentIds != null && departmentIds.Any())
                    {
                        departmentsQuery = departmentsQuery.Where(d => departmentIds.Contains(d.Id));
                    }

                    var departments = await departmentsQuery.ToListAsync();

                    foreach (var dept in departments)
                    {
                        var deptDetailModel = new DepartmentDetailModel
                        {
                            Id = dept.Id,
                            Name = dept.Name,
                            Users = new List<UserDetailModel>()
                        };

                        // Lấy các người dùng trong phòng ban này
                        IQueryable<AppUser> usersQuery = _unitOfWork.AppUserRepository.GetQuery()
                            .Where(u => u.OrganizationId == org.Id && u.DeptId == dept.Id && !u.IsDeleted)
                            .Include(u => u.Role); // Đảm bảo Role được tải

                        // Áp dụng tìm kiếm theo tên đầy đủ, username, hoặc tên hiển thị vai trò của chuyên viên
                        // (nếu có roleSearchTerm) - KHÔNG PHÂN BIỆT HOA THƯỜNG
                        if (!string.IsNullOrWhiteSpace(roleSearchTerm))
                        {
                            var lowerRoleSearchTerm = roleSearchTerm.ToLower();
                            usersQuery = usersQuery.Where(u =>
                                (u.FirstName + " " + u.LastName).ToLower().Contains(lowerRoleSearchTerm) ||
                                u.UserName.ToLower().Contains(lowerRoleSearchTerm) ||
                                (u.RoleDisplayName != null && u.RoleDisplayName.ToLower().Contains(lowerRoleSearchTerm))
                            );
                        }

                        var users = await usersQuery.ToListAsync();

                        foreach (var user in users)
                        {
                            deptDetailModel.Users.Add(new UserDetailModel
                            {
                                Id = user.Id,
                                FullName = $"{user.FirstName} {user.LastName}",
                                Username = user.UserName,
                                Position = user.RoleDisplayName
                            });
                        }
                        orgDetailModel.Departments.Add(deptDetailModel);
                    }
                    resultList.Add(orgDetailModel);
                }

                return ResponseModel<List<LinkedOrganizationDetailModel>>.Success(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting detailed linked organizations for organization {OrgId}", organizationId);
                return ResponseModel<List<LinkedOrganizationDetailModel>>.Error($"Lỗi khi lấy danh sách tổ chức liên kết chi tiết: {ex.Message}");
            }
        }


        /// <summary>
        /// Lấy danh sách tổ chức liên kết với tổ chức của mình (dạng đơn giản), không phân trang.
        /// Hỗ trợ tìm kiếm theo tên tổ chức.
        /// </summary>
        public async Task<ResponseModel<List<SimpleOrganizationViewModel>>> GetSimpleLinkedOrganizationsAsync(int organizationId, string searchTerm = "")
        {

            //VU XUAN TRUONG ĐÃ SỬA  MERGE VÀO NHÉ

            try
            {
                var linkedOrgIds = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                 ol.Status == LinkStatus.Active &&
                                 !ol.IsDeleted)
                    .Select(ol => ol.Organization1Id == organizationId ? ol.Organization2Id : ol.Organization1Id)
                    .ToListAsync();

                if (!linkedOrgIds.Any())
                {
                    return ResponseModel<List<SimpleOrganizationViewModel>>.Success(new List<SimpleOrganizationViewModel>());
                }

                var organizationsQuery = _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => linkedOrgIds.Contains(o.Id) && !o.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    organizationsQuery = organizationsQuery.Where(o => o.Name.Contains(searchTerm));
                }

                var organizations = await organizationsQuery
                    .OrderBy(o => o.Name)
                    .ToListAsync(); 

                var viewModels = organizations.Select(org => new SimpleOrganizationViewModel
                {
                    Id = org.Id.ToString(), 
                    Name = org.Name,
                }).ToList();

                return ResponseModel<List<SimpleOrganizationViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting simple linked organizations for organization {OrgId}", organizationId);
                return ResponseModel<List<SimpleOrganizationViewModel>>.Error($"Lỗi khi lấy danh sách tổ chức liên kết: {ex.Message}");
            }
        }
        

        /// <summary>
        /// Lấy danh sách các tổ chức chưa liên kết với tổ chức hiện tại và không phải là chính tổ chức đó.
        /// Cũng loại trừ các tổ chức có lời mời đang chờ xử lý.
        /// </summary>


        public async Task<ResponseModel<List<SimpleOrganizationViewModel>>> GetUnlinkedOrganizationsAsync(int organizationId, string searchTerm = "", int pageIndex = 1, int pageSize = 20)
        {
            try
            {
                var skip = (pageIndex - 1) * pageSize;

                // Lấy danh sách ID tổ chức đã liên kết
                var linkedOrganizationIds = await _unitOfWork.OrganizationLinkRepository.GetQuery()
                    .Where(ol => (ol.Organization1Id == organizationId || ol.Organization2Id == organizationId) &&
                                ol.Status == LinkStatus.Active &&
                                !ol.IsDeleted)
                    .Select(ol => ol.Organization1Id == organizationId ? ol.Organization2Id : ol.Organization1Id)
                    .ToListAsync();

                // Lấy danh sách ID tổ chức có lời mời pending
                var pendingInvitationOrgIds = await _unitOfWork.OrganizationInvitationRepository.GetQuery()
                    .Where(oi => (oi.SenderOrganizationId == organizationId || oi.ReceiverOrganizationId == organizationId) &&
                                oi.Status == InvitationStatus.Pending &&
                                oi.ExpiryDate > DateTimeOffset.UtcNow &&
                                !oi.IsDeleted)
                    .Select(oi => oi.SenderOrganizationId == organizationId ? oi.ReceiverOrganizationId : oi.SenderOrganizationId)
                    .ToListAsync();

                // Loại trừ các tổ chức đã liên kết, có lời mời pending, và chính tổ chức hiện tại
                var excludedIds = linkedOrganizationIds.Union(pendingInvitationOrgIds).Union(new[] { organizationId }).ToList();

                var query = _unitOfWork.OrganizationRepository.GetQuery()
                    .Where(o => !excludedIds.Contains(o.Id) && !o.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(o => o.Name.Contains(searchTerm) ||
                                            o.Description.Contains(searchTerm)); // Giữ nguyên tìm kiếm theo Description nếu cần
                }

                var organizations = await query
                    .OrderBy(o => o.Name)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                // Chuyển đổi sang SimpleOrganizationViewModel
                var viewModels = organizations.Select(org => new SimpleOrganizationViewModel
                {
                    Id = org.Id.ToString(), // Chuyển đổi Id từ int sang string
                    Name = org.Name,
                }).ToList();

                return ResponseModel<List<SimpleOrganizationViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unlinked organizations for organization {OrgId}", organizationId);
                return ResponseModel<List<SimpleOrganizationViewModel>>.Error($"Lỗi khi lấy danh sách tổ chức có thể liên kết: {ex.Message}");
            }
        }


        #endregion


    }
}
