using DocumentFormat.OpenXml.Office2010.Word;
using Google.Apis.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.EmailModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.Notifications;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentTransferManager
{
    public class DocumentTransferService(IUnitOfWork unitOfWork, INotificationService notificationService, ILogger<DocumentTransferService> logger, IDocumentStatusManager documentStatusManager, 
        IConfiguration configure, IEmailTemplateService emailTemplateService) : IDocumentTransferService
    {

        public async Task<Result<List<DocumentTransfer>>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy)
        {
            logger.LogInformation("Starting to create document transfer for document {DocumentId} by user {CreatedBy}", documentTransfer.DocumentId, createdBy);
            try
            {
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == createdBy).Include(u => u.Organization).FirstOrDefaultAsync();
                if (user == null)
                {
                    return Result<List<DocumentTransfer>>.Failure("User not found");
                }
                // Check if the organization ID is valid
                if (user.Organization == null || user.Organization.Id <= 0)
                {
                    return Result<List<DocumentTransfer>>.Failure("User does not belong to any organization");
                }
                if (documentTransfer.OrganizationIds == null || !documentTransfer.OrganizationIds.Any())
                {
                    return Result<List<DocumentTransfer>>.Failure("No organization IDs provided");
                }
                // Get document details for email content
                var documentDetails = await unitOfWork.DocumentRepository
                    .GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (documentDetails == null)
                {
                    return Result<List<DocumentTransfer>>.Failure("Document not found");
                }
                if(documentDetails.Status == DocumentStatus.SaveTrackingBook)
                {
                // Lấy người ký (Signer) từ bảng SignDocument. Ưu tiên bản ghi do chính createdBy tạo; nếu không có thì lấy bản ghi mới nhất theo CreatedDate
                var signDocument = await unitOfWork.SignDocumentRepository
                    .GetQuery(sd => sd.DocumentId == documentTransfer.DocumentId)
                    .Include(sd => sd.User)
                    .OrderByDescending(sd => sd.CreatedDate)
                    .FirstOrDefaultAsync();
                var signerName = signDocument?.User?.FullName ?? "unknown";
                
                var documentTransfers = new List<DocumentTransfer>();
                foreach (var orgId in documentTransfer.OrganizationIds)
                {
        
                    var departmentIds = documentTransfer.Departments?
                        .Where(d => d.OrganizationId == orgId)
                        .Select(d => d.DepartmentId.ToString()) ?? Enumerable.Empty<string>();
                    var userIds = documentTransfer.Users?
                        .Where(u => u.OrganizationId == orgId)
                        .Select(u => u.UserId.ToString()) ?? Enumerable.Empty<string>();

                    var document = new DocumentTransfer
                    {
                        CreatedBy = createdBy,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        OrganizationId = orgId,
                        DocumentId = documentTransfer.DocumentId,
                        Status = DocumentTransferStatus.Pending,
                        UserIds = userIds.Any() ? string.Join(",", userIds) : null,
                        DepartmentIds = departmentIds.Any() ? string.Join(",", departmentIds) : null,
                        OrganizationSenderId = documentTransfer.OrganizationSenderId,
                        Signer = signerName,
                    };
                    unitOfWork.DocumentTransferRepository.Add(document);
                    documentTransfers.Add(document);

                    logger.LogInformation("Successfully created document transfer {TransferId} for document {DocumentId} by user {CreatedBy}", document.Id, documentTransfer.DocumentId, createdBy);
                    //Update status
                    await documentStatusManager.UpdateStatusDocument(documentTransfer.DocumentId, DocumentStatus.Published);
                    // Update document transfer id in document
                    documentDetails.DocumentTransferId = document.Id;
                    unitOfWork.DocumentRepository.Update(documentDetails);
                    await unitOfWork.SaveChangesAsync();
                    // Create notification
                    await notificationService.CreateNotificationAsync(
                        document.CreatedBy,
                        NotificationType.DocumentTransferCreate,
                        $"Đã tạo công văn chuyển giao với ID {document.Id}",
                        document.CreatedBy
                    );
                    // Send emails for this organization
                    try
                    {
                        var recipientUsers = new List<AppUser>();
                        // Specific users selected for this organization
                        if (userIds.Any())
                        {
                            var userIdInts = userIds
                                .Select(id => int.TryParse(id, out var parsed) ? parsed : (int?)null)
                                .Where(i => i.HasValue)
                                .Select(i => i!.Value)
                                .ToList();
                            if (userIdInts.Count > 0)
                            {
                                var specificUsers = await unitOfWork.AppUserRepository
                                    .GetQuery(u => userIdInts.Contains(u.Id) && u.OrganizationId == orgId)
                                    .Include(u => u.Organization)
                                    .ToListAsync();
                                recipientUsers.AddRange(specificUsers);
                            }
                        }
                        // All users in selected departments for this organization
                        if (departmentIds.Any())
                        {
                            var deptIdInts = departmentIds
                                .Select(id => int.TryParse(id, out var parsed) ? parsed : (int?)null)
                                .Where(i => i.HasValue)
                                .Select(i => i!.Value)
                                .ToList();
                            if (deptIdInts.Count > 0)
                            {
                                var deptUsers = await unitOfWork.AppUserRepository
                                    .GetQuery(u => u.OrganizationId == orgId && deptIdInts.Contains(u.DeptId ?? 0))
                                    .Include(u => u.Organization)
                                    .ToListAsync();
                                recipientUsers.AddRange(deptUsers);
                            }
                        }
                        // Distinct by user Id and ensure email exists
                        var distinctRecipients = recipientUsers
                            .GroupBy(u => u.Id)
                            .Select(g => g.First())
                            .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                            .ToList();
                        foreach (var recipient in distinctRecipients)
                        {
                            await SendDocumentTransferEmailAsync(user, documentDetails, recipient);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error sending document transfer emails for organization {OrgId} and document {DocumentId}", orgId, documentTransfer.DocumentId);
                    }
                }
                await unitOfWork.SaveChangesAsync();
                return Result<List<DocumentTransfer>>.Success(documentTransfers);
                }
                else
                {
                    return Result<List<DocumentTransfer>>.Failure("Document is not store in tracking book.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating document transfer for document {DocumentId} by user {CreatedBy}", documentTransfer.DocumentId, createdBy);
                return Result<List<DocumentTransfer>>.Failure($"Error when create document transfer: {ex.Message}");
            }
        }

        private async Task SendDocumentTransferEmailAsync(AppUser senderUser, Document documentDetails, AppUser recipient)
        {
            try
            {
                // Lấy template email
                var templateDetailsResponse = await emailTemplateService.GetTemplateByKeywordAsync("DOCUMENT_TRANSFER_EMAIL");
                if (!templateDetailsResponse.IsSuccess || templateDetailsResponse.Data == null)
                {
                    logger.LogError("Failed to retrieve email template 'DOCUMENT_TRANSFER_EMAIL'. Error: {Error}", templateDetailsResponse.Message);
                    return; // Không thể gửi email nếu không có template
                }
                var templateDetails = templateDetailsResponse.Data;

                var additionalParams = new Dictionary<string, object>
          {
              { "SenderName", senderUser.FullName },
              { "SenderOrganizationName", senderUser.Organization?.Name ?? "N/A" }, // Đảm bảo có kiểm tra null
              { "DocumentSummary", string.IsNullOrWhiteSpace(documentDetails.DocumentName) ? documentDetails.Summary : documentDetails.DocumentName },
              { "DocumentLink", $"{configure["App:BaseUrl"]}/documents/{documentDetails.Id}" },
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

                var emailResponse = await emailTemplateService.SendEmailAsync(emailRequest);
                if (!emailResponse.IsSuccess)
                {
                    logger.LogError("Failed to queue document transfer email for recipient {RecipientEmail}. Error: {Error}",
                        recipient.Email, emailResponse.Message);
                }
                else
                {
                    logger.LogInformation("Successfully queued document transfer email for recipient {RecipientEmail} for document {DocumentId}",
                        recipient.Email, documentDetails.Id);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error sending document transfer email to {RecipientEmail} for document {DocumentId}",
                    recipient.Email, documentDetails.Id);
            }
        }


        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex)
        {
            logger.LogInformation("Getting document transfers created by user {CreatedBy}, page {PageIndex}, size {PageSize}", created, pageIndex, pageSize);
            try
            {
                var documentList = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.CreatedBy == created).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                logger.LogInformation("Successfully retrieved {Count} document transfers created by user {CreatedBy}", documentList.Count, created);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document transfers created by user {CreatedBy}", created);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }
        public async Task<Result<List<DocumentTransfer>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex)
        {
            logger.LogInformation("Getting document transfers for user {UserId}, page {PageIndex}, size {PageSize}", userId, pageIndex, pageSize);
            try
            {
                //Get user's organization
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == userId).Include(u => u.Organization).FirstOrDefaultAsync();
                // Get organization ID
                int organizationId = user?.Organization?.Id ?? 0;
                if (organizationId <= 0)
                {
                    return Result<List<DocumentTransfer>>.Failure("User does not belong to any organization");
                }
                // Get document transfers for the organization
                var documentList = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.OrganizationId == organizationId).ToListAsync();
                if (documentList == null)
                {
                    return Result<List<DocumentTransfer>>.Failure($"Document transfer not found");
                }
                logger.LogInformation("Successfully retrieved {Count} document transfers for user {UserId}", documentList.Count, userId);
                return Result<List<DocumentTransfer>>.Success(documentList);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document transfers for user {UserId}", userId);
                return Result<List<DocumentTransfer>>.Failure($"Error when get list document transfer: {ex.Message}");
            }
        }

        public async Task<Result<DocumentTransferViewModel>> GetDocumentByDocumentTransferId(int id)
        {
            logger.LogInformation("Getting document by document transfer ID {TransferId}", id);
            try
            {
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == id)
                    .FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document transfer not found");
                }
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTransferViewModel>.Failure("Document not found for the given document transfer ID");
                }

                // Lấy ValueReferenceNumber từ DocumentTrackingBook theo documentId
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == documentTransfer.DocumentId && !dtb.IsDeleted)
                    .FirstOrDefaultAsync();
                var valueReferenceNumber = documentTrackingBook?.ValueReferenceNumber;

                List<int> UserIds = string.IsNullOrWhiteSpace(documentTransfer.UserIds)
                    ? new List<int>()
                    : documentTransfer.UserIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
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
                    Signer = documentTransfer.Signer,
                    ValueReferenceNumber = valueReferenceNumber,
                    Document = new Document
                    {
                        Id = document.Id,
                        CategoryId = document.CategoryId,
                        Summary = document.Summary,
                        Urgency = document.Urgency,
                        Security = document.Security,
                        Type = document.Type,
                        ProcessingContent = document.ProcessingContent,
                        ProcessingEndDate = document.ProcessingEndDate
                    }
                };
                logger.LogInformation("Successfully retrieved document transfer view model for transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Success(documentTransferViewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document by document transfer ID {TransferId}", id);
                return Result<DocumentTransferViewModel>.Failure($"Error when get document by document transfer id: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created)
        {
            logger.LogInformation("Starting to accept document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
            try
            {
                // Check if the document transfer exists
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == documentTransferId).FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<bool>.Failure("Document transfer not found");
                }
                // Check if the document is exists
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found for the given document transfer ID");
                }
                // Get the user who is accepting the document transfer
                var user = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == created)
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
                    ProcessingContent = document.ProcessingContent,
                    ProcessingEndDate = document.ProcessingEndDate
                };
                unitOfWork.DocumentRepository.Add(documentArrive);  
                await unitOfWork.SaveChangesAsync();
        
                // Update the status of the document transfer to Accepted
                documentTransfer.Status = DocumentTransferStatus.Accepted;
                unitOfWork.DocumentTransferRepository.Update(documentTransfer);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentTransferAccepted,
                    $"Bạn đã chấp nhận công văn chuyển giao với ID {documentTransferId}",
                    created
                );
                logger.LogInformation("Successfully accepted document transfer {TransferId} by user {CreatedBy}, created document {DocumentId}", documentTransferId, created, documentArrive.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
    }
}
