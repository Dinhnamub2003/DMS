using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration; // Thêm using này
using Project.Service.Service.Email; // Thêm using này
using Project.Service.Service.Email.TemplateService; // Thêm using này
using Project.Model.Model.EmailModel; // Thêm using này
using Project.Common.Helper; // Thêm using này

namespace Project.Service.Service.DocumentTransferManager
{
    public class DocumentTransferService : IDocumentTransferService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly ILogger<DocumentTransferService> _logger;
        private readonly IDocumentStatusManager _documentStatusManager;
        private readonly IEmailSender _emailSender; // Thêm field này
        private readonly IConfiguration _configuration; // Thêm field này
        private readonly IEmailTemplateService _emailTemplateService; // Thêm field này

        public DocumentTransferService(
            IUnitOfWork unitOfWork,
            INotificationService notificationService,
            ILogger<DocumentTransferService> logger,
            IDocumentStatusManager documentStatusManager,
            IEmailSender emailSender, // Thêm vào constructor
            IConfiguration configuration, // Thêm vào constructor
            IEmailTemplateService emailTemplateService) // Thêm vào constructor
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _logger = logger;
            _documentStatusManager = documentStatusManager;
            _emailSender = emailSender; // Gán giá trị
            _configuration = configuration; // Gán giá trị
            _emailTemplateService = emailTemplateService; // Gán giá trị
        }

        public async Task<Result<List<DocumentTransfer>>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy)
        {
            _logger.LogInformation("Bắt đầu tạo công văn chuyển giao cho tài liệu {DocumentId} bởi người dùng {CreatedBy}", documentTransfer.DocumentId, createdBy);

            try
            {
                // 1. Lấy thông tin người tạo (người gửi)
                var senderUser = await _unitOfWork.AppUserRepository.GetQuery(u => u.Id == createdBy)
                                              .Include(u => u.Organization)
                                              .FirstOrDefaultAsync();

                if (senderUser == null)
                {
                    _logger.LogWarning("Người dùng tạo (ID: {CreatedBy}) không tìm thấy.", createdBy);
                    return Result<List<DocumentTransfer>>.Failure("Không tìm thấy người dùng tạo.");
                }
                if (senderUser.Organization == null || senderUser.Organization.Id <= 0)
                {
                    _logger.LogWarning("Người dùng tạo (ID: {CreatedBy}) không thuộc bất kỳ tổ chức nào.", createdBy);
                    return Result<List<DocumentTransfer>>.Failure("Người dùng tạo không thuộc bất kỳ tổ chức nào.");
                }

                // 2. Kiểm tra danh sách tổ chức nhận
                if (documentTransfer.OrganizationIds == null || !documentTransfer.OrganizationIds.Any())
                {
                    _logger.LogWarning("Không có ID tổ chức nào được cung cấp để chuyển giao tài liệu {DocumentId}.", documentTransfer.DocumentId);
                    return Result<List<DocumentTransfer>>.Failure("Không có ID tổ chức nào được cung cấp.");
                }

                // 3. Lấy thông tin công văn
                var documentDetails = await _unitOfWork.DocumentRepository.GetByIdAsync(documentTransfer.DocumentId);
                if (documentDetails == null)
                {
                    _logger.LogWarning("Không tìm thấy tài liệu với ID: {DocumentId}.", documentTransfer.DocumentId);
                    return Result<List<DocumentTransfer>>.Failure("Không tìm thấy tài liệu.");
                }

                var documentTransfers = new List<DocumentTransfer>();

                // Tập hợp tất cả người nhận duy nhất để gửi email/thông báo một lần
                var allUniqueRecipients = new HashSet<AppUser>();

                _logger.LogInformation("Bắt đầu xử lý chuyển giao cho {OrgCount} tổ chức.", documentTransfer.OrganizationIds.Count);

                foreach (var orgId in documentTransfer.OrganizationIds)
                {
                    _logger.LogInformation("Đang xử lý tổ chức ID: {OrgId} cho tài liệu {DocumentId}.", orgId, documentTransfer.DocumentId);

                    // Lấy danh sách ID người dùng cụ thể được chọn cho tổ chức này
                    var explicitUserIdsForOrg = documentTransfer.Users?
                        .Where(u => u.OrganizationId == orgId)
                        .Select(u => u.UserId)
                        .ToList() ?? new List<int>();

                    _logger.LogInformation("Người dùng được chỉ định rõ ràng cho tổ chức {OrgId}: {UserIds}", orgId, explicitUserIdsForOrg.Any() ? string.Join(", ", explicitUserIdsForOrg) : "Không có");

                    // Lấy danh sách ID phòng ban được chọn cho tổ chức này
                    var departmentIdsForOrg = documentTransfer.Departments?
                        .Where(d => d.OrganizationId == orgId)
                        .Select(d => d.DepartmentId)
                        .ToList() ?? new List<int>();

                    _logger.LogInformation("Phòng ban được chỉ định cho tổ chức {OrgId}: {DeptIds}", orgId, departmentIdsForOrg.Any() ? string.Join(", ", departmentIdsForOrg) : "Không có");

                    // Tập hợp tất cả ID người nhận duy nhất cho tổ chức hiện tại
                    var currentOrgRecipientIds = new HashSet<int>();

                    // Thêm người dùng được chọn trực tiếp
                    foreach (var userId in explicitUserIdsForOrg)
                    {
                        currentOrgRecipientIds.Add(userId);
                    }

                    // Thêm người dùng thuộc các phòng ban được chọn
                    if (departmentIdsForOrg.Any())
                    {
                        _logger.LogInformation("Đang truy vấn người dùng trong các phòng ban {DeptIds} thuộc tổ chức {OrgId}.", string.Join(", ", departmentIdsForOrg), orgId);
                        var usersInSelectedDepartments = await _unitOfWork.AppUserRepository.GetQuery()
                            .Where(u => u.OrganizationId == orgId && u.DeptId.HasValue && departmentIdsForOrg.Contains(u.DeptId.Value) && !u.IsDeleted)
                            .Select(u => u.Id)
                            .ToListAsync();

                        _logger.LogInformation("Tìm thấy {Count} người dùng trong các phòng ban đã chọn cho tổ chức {OrgId}. IDs: {UserIds}", usersInSelectedDepartments.Count, orgId, usersInSelectedDepartments.Any() ? string.Join(", ", usersInSelectedDepartments) : "Không có");

                        foreach (var userId in usersInSelectedDepartments)
                        {
                            currentOrgRecipientIds.Add(userId);
                        }
                    }

                    _logger.LogInformation("Tổng số người nhận duy nhất cho tổ chức {OrgId}: {Count}. IDs: {RecipientIds}", orgId, currentOrgRecipientIds.Count, currentOrgRecipientIds.Any() ? string.Join(", ", currentOrgRecipientIds) : "Không có");

                    // Lấy thông tin AppUser của tất cả người nhận duy nhất cho tổ chức hiện tại
                    var recipientUsersForCurrentOrg = new List<AppUser>();
                    if (currentOrgRecipientIds.Any())
                    {
                        recipientUsersForCurrentOrg = await _unitOfWork.AppUserRepository.GetQuery()
                            .Where(u => currentOrgRecipientIds.Contains(u.Id) && !u.IsDeleted)
                            .ToListAsync();
                        _logger.LogInformation("Đã lấy thông tin chi tiết cho {Count} người nhận trong tổ chức {OrgId}.", recipientUsersForCurrentOrg.Count, orgId);
                    }

                    // Thêm người nhận của tổ chức hiện tại vào danh sách người nhận chung
                    foreach (var recipientUser in recipientUsersForCurrentOrg)
                    {
                        allUniqueRecipients.Add(recipientUser);
                    }

                    // Tạo đối tượng DocumentTransfer cho tổ chức này
                    var document = new DocumentTransfer
                    {
                        CreatedBy = createdBy,
                        CreatedDate = DateTime.Now,
                        OrganizationId = orgId,
                        DocumentId = documentTransfer.DocumentId,
                        Status = DocumentTransferStatus.Pending,
                        UserIds = explicitUserIdsForOrg.Any() ? string.Join(",", explicitUserIdsForOrg) : null,
                        DepartmentIds = departmentIdsForOrg.Any() ? string.Join(",", departmentIdsForOrg) : null,
                    };
                    _unitOfWork.DocumentTransferRepository.Add(document);
                    documentTransfers.Add(document);

                    _logger.LogInformation("Đã tạo đối tượng DocumentTransfer cho tài liệu {DocumentId} đến tổ chức {OrgId}.", documentTransfer.DocumentId, orgId);
                }

                // 4. Lưu thay đổi vào DB trước khi gửi email/thông báo để có ID chính xác
                _logger.LogInformation("Đang lưu các thay đổi vào cơ sở dữ liệu.");
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Đã lưu các thay đổi thành công.");

                // 5. Cập nhật trạng thái công văn (chỉ cần làm một lần)
                _logger.LogInformation("Đang cập nhật trạng thái tài liệu {DocumentId} thành '{Status}'.", documentTransfer.DocumentId, DocumentStatus.Published);
                await _documentStatusManager.UpdateStatusDocument(documentTransfer.DocumentId, DocumentStatus.Published);
                _logger.LogInformation("Đã cập nhật trạng thái tài liệu thành công.");

                // 6. Gửi thông báo cho người tạo (người gửi)
                _logger.LogInformation("Đang gửi thông báo cho người tạo (ID: {SenderId}).", senderUser.Id);
                var senderNotificationResult = await _notificationService.CreateNotificationAsync(
                    senderUser.Id,
                    NotificationType.DocumentTransferCreate,
                    $"Bạn đã tạo công văn chuyển giao '{documentDetails.Summary}' (ID: {documentTransfer.DocumentId}).",
                    senderUser.Id,
                    documentTransfer.DocumentId,
                    "Document"
                );

                if (!senderNotificationResult.IsSuccess)
                {
                    _logger.LogWarning("Không thể tạo thông báo cho người gửi (ID: {SenderId}). Lỗi: {Error}", senderUser.Id, senderNotificationResult.Error);
                }
                else
                {
                    _logger.LogInformation("Đã gửi thông báo cho người gửi (ID: {SenderId}) thành công.", senderUser.Id);
                }

                // 7. Gửi thông báo và email đến người nhận
                _logger.LogInformation("Bắt đầu gửi thông báo và email cho {RecipientCount} người nhận duy nhất.", allUniqueRecipients.Count);
                foreach (var recipient in allUniqueRecipients)
                {
                    _logger.LogInformation("Đang gửi thông báo cho người nhận (ID: {RecipientId}).", recipient.Id);
                    var notificationResult = await _notificationService.CreateNotificationAsync(
                        recipient.Id,
                        NotificationType.DocumentTransferCreate,
                        $"Bạn đã nhận được công văn chuyển giao: '{documentDetails.Summary}' từ tổ chức '{senderUser.Organization.Name}'.",
                        senderUser.Id,
                        documentTransfer.DocumentId,
                        "Document",
                        $"{_configuration["App:BaseUrl"]}/documents/{documentTransfer.DocumentId}"
                    );

                    if (!notificationResult.IsSuccess)
                    {
                        _logger.LogWarning("Không thể tạo thông báo cho người nhận (ID: {RecipientId}). Lỗi: {Error}",
                            recipient.Id, notificationResult.Error);
                    }
                    else
                    {
                        _logger.LogInformation("Đã gửi thông báo cho người nhận (ID: {RecipientId}) thành công.", recipient.Id);
                    }

                    _logger.LogInformation("Đang gửi email cho người nhận (ID: {RecipientId}).", recipient.Id);
                    // Giả sử SendDocumentTransferEmailAsync cũng có thể được log kết quả
                    await SendDocumentTransferEmailAsync(senderUser, documentDetails, recipient);
                    _logger.LogInformation("Đã gửi email cho người nhận (ID: {RecipientId}).", recipient.Id);
                }

                _logger.LogInformation("Hoàn tất quá trình tạo công văn chuyển giao và gửi thông báo cho tài liệu {DocumentId} bởi người dùng {CreatedBy}.", documentTransfer.DocumentId, createdBy);
                return Result<List<DocumentTransfer>>.Success(documentTransfers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xảy ra khi tạo công văn chuyển giao cho tài liệu {DocumentId} bởi người dùng {CreatedBy}. Lỗi: {ErrorMessage}", documentTransfer.DocumentId, createdBy, ex.Message);
                return Result<List<DocumentTransfer>>.Failure($"Lỗi khi tạo công văn chuyển giao: {ex.Message}");
            }
        }




        /// <summary>
        /// Gửi email thông báo chuyển giao công văn đến một người nhận cụ thể.
        /// </summary>
        /// <param name="senderUser">Người dùng đã tạo và gửi công văn.</param>
        /// <param name="documentDetails">Thông tin chi tiết của công văn được chuyển giao.</param>
        /// <param name="recipient">Người dùng sẽ nhận email thông báo.</param>
        private async Task SendDocumentTransferEmailAsync(AppUser senderUser, Document documentDetails, AppUser recipient)
        {
            try
            {
                // Lấy template email
                var templateDetailsResponse = await _emailTemplateService.GetTemplateByKeywordAsync("DOCUMENT_TRANSFER_EMAIL");
                if (!templateDetailsResponse.IsSuccess || templateDetailsResponse.Data == null)
                {
                    _logger.LogError("Failed to retrieve email template 'DOCUMENT_TRANSFER_EMAIL'. Error: {Error}", templateDetailsResponse.Message);
                    return; // Không thể gửi email nếu không có template
                }
                var templateDetails = templateDetailsResponse.Data;

                var additionalParams = new Dictionary<string, object>
                {
                    { "SenderName", senderUser.FullName },
                    { "SenderOrganizationName", senderUser.Organization?.Name ?? "N/A" }, // Đảm bảo có kiểm tra null
                    { "DocumentSummary", documentDetails.Summary },
                    { "DocumentSymbolNumber", documentDetails.SymbolNumber ?? "N/A" },
                    { "DocumentLink", $"{_configuration["App:BaseUrl"]}/documents/{documentDetails.Id}" },
                    { "RecipientName", recipient.FullName },
                    { "RecipientEmail", recipient.Email }
                };

                var emailRequest = new EmailRequestDto
                {
                    TemplateKeyword = "DOCUMENT_TRANSFER_EMAIL",
                    Parameters = EmailTemplateParameterBuilder.BuildParameters(
                        new { Sender = senderUser, Document = documentDetails, Recipient = recipient }, // Truyền đối tượng ẩn danh
                        templateDetails.AvailablePlaceholders,
                        additionalParams
                    ),
                    OverrideToList = recipient.Email
                };

                var emailResponse = await _emailTemplateService.SendEmailAsync(emailRequest);
                if (!emailResponse.IsSuccess)
                {
                    _logger.LogError("Failed to queue document transfer email for recipient {RecipientEmail}. Error: {Error}",
                        recipient.Email, emailResponse.Message);
                }
                else
                {
                    _logger.LogInformation("Successfully queued document transfer email for recipient {RecipientEmail} for document {DocumentId}",
                        recipient.Email, documentDetails.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending document transfer email to {RecipientEmail} for document {DocumentId}",
                    recipient.Email, documentDetails.Id);
            }
        }

        // Các phương thức khác giữ nguyên
        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex)
        {
            _logger.LogInformation("Getting document transfers created by user {CreatedBy}, page {PageIndex}, size {PageSize}", created, pageIndex, pageSize);
            try
            {
                var documentList = await _unitOfWork.DocumentTransferRepository.GetQuery(d => d.CreatedBy == created).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                _logger.LogInformation("Successfully retrieved {Count} document transfers created by user {CreatedBy}", documentList.Count, created);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document transfers created by user {CreatedBy}", created);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }
        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex)
        {
            _logger.LogInformation("Getting document transfers for user {UserId}, page {PageIndex}, size {PageSize}", userId, pageIndex, pageSize);
            try
            {
                //Get user's organization
                var user = await _unitOfWork.AppUserRepository.GetQuery(u => u.Id == userId).Include(u => u.Organization).FirstOrDefaultAsync();
                // Get organization ID
                int organizationId = user?.Organization?.Id ?? 0;
                if (organizationId <= 0)
                {
                    return Result<List<DocumentTransfer>>.Failure("User does not belong to any organization");
                }
                // Get document transfers for the organization
                var documentList = await _unitOfWork.DocumentTransferRepository.GetQuery(d => d.OrganizationId == organizationId).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                _logger.LogInformation("Successfully retrieved {Count} document transfers for user {UserId}", documentList.Count, userId);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document transfers for user {UserId}", userId);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }

        public async Task<Result<DocumentTransferViewModel>> GetDocumentByDocumentTransferId(int id)
        {
            _logger.LogInformation("Getting document by document transfer ID {TransferId}", id);
            try
            {
                var documentTransfer = await _unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == id)
                    .FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document transfer not found");
                }
                var document = await _unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document not found for the given document transfer ID");
                }
                List<int> UserIds = documentTransfer.UserIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => int.Parse(id.Trim()))
                    .ToList();
                // Map Document to DocumentTransferViewModel
                var documentTransferViewModel = new DocumentTransferViewModel
                {
                    DoucmentId = documentTransfer.DocumentId,
                    CreatedBy = documentTransfer.CreatedBy,
                    CreatedDate = documentTransfer.CreatedDate,
                    OrganizationId = documentTransfer.OrganizationId,
                    Status = documentTransfer.Status,
                    UserIds = UserIds,
                    Document = new Document
                    {
                        Id = document.Id,
                        CategoryId = document.CategoryId,
                        Summary = document.Summary,
                        Urgency = document.Urgency,
                        Security = document.Security,
                        Type = document.Type,
                        SymbolNumber = document.SymbolNumber,
                        Location = document.Location,
                        ProcessingContent = document.ProcessingContent,
                        ProcessingEndDate = document.ProcessingEndDate
                    }
                };
                _logger.LogInformation("Successfully retrieved document transfer view model for transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Success(documentTransferViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document by document transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Failure($"Error when get document by document transfer id: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created)
        {
            _logger.LogInformation("Starting to accept document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
            try
            {
                // Check if the document transfer exists
                var documentTransfer = await _unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == documentTransferId).FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<bool>.Failure("Document transfer not found");
                }
                // Check if the document is exists
                var document = await _unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found for the given document transfer ID");
                }
                // Get the user who is accepting the document transfer
                var user = await _unitOfWork.AppUserRepository.GetQuery(u => u.Id == created)
                    .Include(u => u.Department)
                    .Include(u => u.Organization)
                    .FirstOrDefaultAsync();
                // Check if user exists
                if (user == null)
                {
                    return Result<bool>.Failure("User not found");
                }
                // Get user's organization and department
                var organizationId = user.Organization.Id;
                var departmentId = user.Department.Id;
                // Create a new document with the same properties as the original document
                var documentArrive = new Document
                {
                    CreatedBy = created,
                    CreatedDate = DateTime.Now,
                    CategoryId = document.CategoryId,
                    DeptId = departmentId,
                    OrganizationId = organizationId,
                    Summary = document.Summary,
                    Urgency = document.Urgency,
                    Security = document.Security,
                    Type = DocumentType.IncommingDocument,
                    SymbolNumber = document.SymbolNumber,
                    Location = LocationType.Arrive,
                    ProcessingContent = document.ProcessingContent,
                    ProcessingEndDate = document.ProcessingEndDate
                };
                _unitOfWork.DocumentRepository.Add(documentArrive);
                await _unitOfWork.SaveChangesAsync();

                // Update the status of the document transfer to Accepted
                documentTransfer.Status = DocumentTransferStatus.Accepted;
                _unitOfWork.DocumentTransferRepository.Update(documentTransfer);
                await _unitOfWork.SaveChangesAsync();
                await _notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentTransferAccepted,
                    $"Bạn đã chấp nhận công văn chuyển giao với ID {documentTransferId}",
                    created
                );
                _logger.LogInformation("Successfully accepted document transfer {TransferId} by user {CreatedBy}, created document {DocumentId}", documentTransferId, created, documentArrive.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
    }
}
