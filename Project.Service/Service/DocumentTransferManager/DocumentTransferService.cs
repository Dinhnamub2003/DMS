using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using Google.Apis.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.EmailModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.FileUploadManager;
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
        IConfiguration configure, IEmailTemplateService emailTemplateService, IDocumentShareService documentShareService, IDocumentProcessService documentProcessService, 
        IDocumentTrackingBookService documentTrackingBookService, IFileService fileService) : IDocumentTransferService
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
                //if (documentTransfer.OrganizationIds == null || !documentTransfer.OrganizationIds.Any())
                //{
                //    return Result<List<DocumentTransfer>>.Failure("No organization IDs provided");
                //}
                // Get document details for email content
                var documentDetails = await unitOfWork.DocumentRepository
                    .GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .FirstOrDefaultAsync();
                if (documentDetails == null)
                {
                    return Result<List<DocumentTransfer>>.Failure("Document not found");
                }

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                        .Where(ds => ds.DocumentId == documentDetails.Id && ds.UserId == createdBy && !ds.IsDeleted)
                        .OrderByDescending(ds => ds.ModifiedDate)
                        .FirstOrDefaultAsync();

                if (documentShare == null)
                {
                    return Result<List<DocumentTransfer>>.Failure("Document share not found for this user.");
                }

                if (documentDetails.Status == DocumentStatus.AddSymbolNumber)
                {
                    // Lấy người ký (Signer) từ bảng SignDocument. Ưu tiên bản ghi do chính createdBy tạo; nếu không có thì lấy bản ghi mới nhất theo CreatedDate
                    var signDocument = await unitOfWork.SignDocumentRepository
                        .GetQuery(sd => sd.DocumentId == documentTransfer.DocumentId)
                        .Include(sd => sd.User)
                        .OrderByDescending(sd => sd.CreatedDate)
                        .FirstOrDefaultAsync();
                    var signerName = signDocument?.User?.FullName ?? "unknown";
                    
                    // Tối ưu: Lấy tất cả thông tin cần thiết trong 1 lần query
                    var allOrgIds = new HashSet<int>();
                    if (documentTransfer.OrganizationIds != null)
                        allOrgIds.UnionWith(documentTransfer.OrganizationIds);
                    if (documentTransfer.Departments != null)
                        allOrgIds.UnionWith(documentTransfer.Departments.Select(d => d.OrganizationId));
                    if (documentTransfer.Users != null)
                        allOrgIds.UnionWith(documentTransfer.Users.Select(u => u.OrganizationId));

                    var allDeptIds = documentTransfer.Departments?.Select(d => d.DepartmentId).ToList() ?? new List<int>();
                    var allUserIds = documentTransfer.Users?.Select(u => u.UserId).ToList() ?? new List<int>();

                    // Query tất cả thông tin cần thiết
                    var organizations = await unitOfWork.OrganizationRepository
                        .GetQuery(o => allOrgIds.Contains(o.Id))
                        .Select(o => new { o.Id, o.Name })
                        .ToListAsync();

                    var departments = await unitOfWork.DepartmentRepository
                        .GetQuery(d => allDeptIds.Contains(d.Id))
                        .Select(d => new { d.Id, d.Name, d.OrganizationId })
                        .ToListAsync();

                    var users = await unitOfWork.AppUserRepository
                        .GetQuery(u => allUserIds.Contains(u.Id))
                        .Select(u => new { u.Id, u.FullName, u.OrganizationId })
                        .ToListAsync();

                    // Tạo hashmap để xử lý logic chuyển giao
                    var organizationHashMap = documentTransfer.CreateOrganizationHashMap();
                    
                    var documentTransfers = new List<DocumentTransfer>();
                    
                    // Tạo DocumentTransfer cho từng organization
                    foreach (var kvp in organizationHashMap)
                    {
                        var orgId = kvp.Key;
                        var transferInfo = kvp.Value;
                        
                        var document = new DocumentTransfer
                        {
                            CreatedBy = createdBy,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            Status = DocumentTransferStatus.Pending,
                            DocumentId = documentTransfer.DocumentId,
                            OrganizationId = orgId,
                            OrganizationSenderId = documentTransfer.OrganizationSenderId,
                            Signer = signerName,
                        };
                        
                        // Xử lý DepartmentIds và UserIds dựa trên transferInfo
                        if (!string.IsNullOrEmpty(transferInfo))
                        {
                            if (transferInfo.Contains("dept:"))
                            {
                                var deptPart = transferInfo.Split(';')[0];
                                var deptIds = deptPart.Replace("dept:", "");
                                document.DepartmentIds = deptIds;
                            }
                            
                            if (transferInfo.Contains("user:"))
                            {
                                var userPart = transferInfo.Split(';').LastOrDefault();
                                if (userPart.StartsWith("user:"))
                                {
                                    var userIds = userPart.Replace("user:", "");
                                    document.UserIds = userIds;
                                }
                            }
                        }
                        
                        unitOfWork.DocumentTransferRepository.Add(document);
                        documentTransfers.Add(document);
                    }
                    
                    // Tạo Receivers list với đầy đủ thông tin
                    var receivers = new List<ReceiverInfoModel>();
                    
                    // Thêm organizations nhận chung
                    if (documentTransfer.OrganizationIds?.Any() == true)
                    {
                        var orgReceivers = organizations
                            .Where(o => documentTransfer.OrganizationIds.Contains(o.Id))
                            .ToList();
                        
                        if (orgReceivers.Any())
                        {
                                                    // Tạo receiver cho từng organization
                        foreach (var org in orgReceivers)
                        {
                            receivers.Add(new ReceiverInfoModel
                            {
                                Type = "organization",
                                OrganizationId = org.Id,
                                OrganizationNames = org.Name
                            });
                        }
                        }
                    }
                    
                    // Thêm departments cụ thể
                    if (documentTransfer.Departments?.Any() == true)
                    {
                        var deptReceivers = departments
                            .Where(d => documentTransfer.Departments.Any(dt => dt.DepartmentId == d.Id))
                            .ToList();
                        
                        // Tạo receiver cho từng department
                        foreach (var dept in deptReceivers)
                        {
                            var org = organizations.FirstOrDefault(o => o.Id == dept.OrganizationId);
                            receivers.Add(new ReceiverInfoModel
                            {
                                Type = "department",
                                OrganizationId = dept.OrganizationId,
                                OrganizationNames = org?.Name,
                                DepartmentId = dept.Id,
                                DepartmentNames = dept.Name
                            });
                        }
                    }
                    
                    // Thêm users cụ thể
                    if (documentTransfer.Users?.Any() == true)
                    {
                        var userReceivers = users
                            .Where(u => documentTransfer.Users.Any(ut => ut.UserId == u.Id))
                            .ToList();
                        
                        // Tạo receiver cho từng user
                        foreach (var u in userReceivers)
                        {
                            var org = organizations.FirstOrDefault(o => o.Id == u.OrganizationId);
                            receivers.Add(new ReceiverInfoModel
                            {
                                Type = "user",
                                OrganizationId = u.OrganizationId,
                                OrganizationNames = org?.Name,
                                UserId = u.Id,
                                UserNames = u.FullName
                            });
                        }
                    }
                    
                    // Update status và lưu vào database
                    await documentStatusManager.UpdateStatusDocument(documentTransfer.DocumentId, DocumentStatus.Published);
                    
                    // Update DocumentTrackingBook với PublishDate và Receivers
                    var updateModel = new DocumentTrackingBookUpdateModel
                    {
                        DocumentId = documentTransfer.DocumentId,
                        PublishDate = DateTime.Now,
                        Receivers = receivers
                    };
                    await documentTrackingBookService.UpdateDocumentTrackingBook(updateModel);

                    var _updateModel = new DocumentProcessUpdateModel
                    {
                        DocumentShareId = documentShare.Id,
                        Status = ProcessStatus.Publish
                    };
                    var resultProcess = await documentProcessService.UpdateDocumentProcess(_updateModel);
                    if (resultProcess.IsSuccess)
                    {
                        await documentShareService.FinishDocument((int)documentShare.Id);
                    }

                    await unitOfWork.SaveChangesAsync();
                    return Result<List<DocumentTransfer>>.Success(documentTransfers);
                }
                else
                {
                    return Result<List<DocumentTransfer>>.Failure("The document has not been assigned a symbol number..");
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
        public async Task<Result<List<DocumentTransferViewModel>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex)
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
                    return Result<List<DocumentTransferViewModel>>.Failure("User does not belong to any organization");
                }
                
                // Get document transfers for the organization with pagination and join Document and DocumentTrackingBook
                var query = unitOfWork.DocumentTransferRepository.GetQuery(d => d.OrganizationId == organizationId && d.Status == DocumentTransferStatus.Pending);
                
                // Apply pagination
                var totalCount = await query.CountAsync();
                var documentTransfers = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Include(dt => dt.Documents)
                    .ToListAsync();
                
                if (documentTransfers == null || !documentTransfers.Any())
                {
                    return Result<List<DocumentTransferViewModel>>.Success(new List<DocumentTransferViewModel>());
                }
                
                // Convert to ViewModel
                var viewModels = new List<DocumentTransferViewModel>();
                foreach (var transfer in documentTransfers)
                {
                    // Get Document information
                    var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == transfer.DocumentId)
                        .Include(d => d.FileUploads)
                        .FirstOrDefaultAsync();
                    
                    // Get DocumentTrackingBook information
                    var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == transfer.DocumentId)
                        .FirstOrDefaultAsync();
                    
                    // Get Organization Sender information
                    var organizationSender = await unitOfWork.OrganizationRepository.GetByIdAsync(transfer.OrganizationSenderId);
                    
                    // Get File paths
                    var filePaths = new List<string>();
                    if (document?.FileUploads != null)
                    {
                        filePaths = document.FileUploads.Select(f => f.Path).ToList();
                    }
                    
                    var viewModel = new DocumentTransferViewModel
                    {
                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = documentTrackingBook?.ValueReferenceNumber,
                        
                        // Trích yếu (từ Document)
                        Summary = document?.Summary,
                        
                        // Đơn vị ban hành (từ DocumentTransfer)
                        OrganizationSenderId = transfer.OrganizationSenderId,
                        OrganizationSenderName = organizationSender?.Name,

                        DepartmentId = transfer.Documents.Select(d => d.DeptId).FirstOrDefault(),
                        DepartmentName = transfer.Documents.Select(d => d.Department.Name).FirstOrDefault(),

                        // Ngày đến (từ DocumentTrackingBook)
                        ArriveDate = documentTrackingBook?.ArriveDate,
                        
                        // Độ khẩn (từ Document)
                        Urgency = document?.Urgency ?? UrgencyLevel.Normal,
                        
                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,
                        
                        // Thông tin bổ sung
                        DocumentId = transfer.DocumentId,
                        OrganizationId = transfer.OrganizationId,
                        Status = transfer.Status,
                        CreatedDate = transfer.CreatedDate
                    };
                    viewModels.Add(viewModel);
                }
                
                logger.LogInformation("Successfully retrieved {Count} document transfers for user {UserId} (Page {PageIndex}, Total: {TotalCount})", 
                    viewModels.Count, userId, pageIndex, totalCount);
                    
                return Result<List<DocumentTransferViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document transfers for user {UserId}", userId);
                return Result<List<DocumentTransferViewModel>>.Failure($"Error when get list document transfer: {ex.Message}");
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
                    DocumentId = documentTransfer.DocumentId,
                    CreatedDate = documentTransfer.CreatedDate,
                    OrganizationId = documentTransfer.OrganizationId,
                    Status = documentTransfer.Status,
                    ValueReferenceNumber = valueReferenceNumber,
                    Summary = document.Summary,
                    OrganizationSenderId = documentTransfer.OrganizationSenderId,
                    Urgency = document.Urgency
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

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int workflowId, int created)
        {
            logger.LogInformation("Starting to accept document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
            try
            {
                // Check if the document transfer exists
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == documentTransferId)
                    .Include(d => d.Documents)
                    .ThenInclude(d => d.FileUploads)
                    .FirstOrDefaultAsync();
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
                    Type = DocumentType.IncommingDocument,
                    Summary = document.Summary,
                    Urgency = document.Urgency,
                    Security = document.Security,
                    CategoryId = document.CategoryId,
                    DeptId = departmentId,
                    OrganizationId = organizationId,
                    WorkflowId = workflowId,
                    DocumentTransferId = documentTransferId
                };
                unitOfWork.DocumentRepository.Add(documentArrive);  
               
                // Copy all file uploads from the original document to the new document
                if (document.FileUploads.Any())
                {
                    foreach (var fileUpload in document.FileUploads)
                    {
                        await CopyExistingFile(documentArrive, fileUpload, created);
                    }
                }

                documentTransfer.Status = DocumentTransferStatus.Accepted;
                unitOfWork.DocumentTransferRepository.Update(documentTransfer);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully accepted document transfer {TransferId} by user {CreatedBy}, created document {DocumentId}", documentTransferId, created, documentArrive.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
        public async Task HandleFileUploadUnEncrypt(Document document, IFormFile file, bool isRelated, int userId)
        {
            // Đọc nội dung file gốc
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var contentBytes = ms.ToArray();

            // Upload file gốc lên Azure Blob (không mã hóa)
            var filePath = await fileService.SaveUnEncryptedFileToDiskAsync(contentBytes, file.FileName); // hoặc đổi tên method cho đúng, ví dụ: SaveRawFileToDiskAsync

            // Tạo entity không mã hóa
            var fileUpload = new FileUpload
            {
                DocumentId = document.Id,
                Version = "1.0",
                Path = filePath,
                FileSize = file.Length,
                IsEncryptedFile = false,
                EncryptedKey = "",
                EncryptedFileName = file.FileName,
                IsRelatedDoc = isRelated,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow,
                CreatedBy = userId
            };

            unitOfWork.FileUploadRepository.Add(fileUpload);
            await unitOfWork.SaveChangesAsync();

        }

        private async Task CopyExistingFile(Document newDocument, FileUpload existingFile, int userId)
        {
            try
            {
                // Generate new file path for the copied file
                var fileName = Path.GetFileName(existingFile.EncryptedFileName);
                var newFilePath = await fileService.SaveUnEncryptedFileToDiskAsync(
                    await GetFileBytes(existingFile.Path), 
                    fileName
                );

                // Create new FileUpload record
                var newFileUpload = new FileUpload
                {
                    DocumentId = newDocument.Id,
                    Version = existingFile.Version,
                    Path = newFilePath,
                    FileSize = existingFile.FileSize,
                    IsEncryptedFile = existingFile.IsEncryptedFile,
                    EncryptedKey = existingFile.EncryptedKey,
                    EncryptedFileName = existingFile.EncryptedFileName,
                    IsRelatedDoc = existingFile.IsRelatedDoc,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = userId
                };

                unitOfWork.FileUploadRepository.Add(newFileUpload);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error copying file {FileName} for document {DocumentId}", 
                    existingFile.EncryptedFileName, newDocument.Id);
                throw;
            }
        }

        private async Task<byte[]> GetFileBytes(string filePath)
        {
            // Read file content from existing path
            if (File.Exists(filePath))
            {
                return await File.ReadAllBytesAsync(filePath);
            }
            
            // If file doesn't exist on disk, try to get from file service
            // This depends on your file service implementation
            throw new FileNotFoundException($"File not found at path: {filePath}");
        }
    }
}
