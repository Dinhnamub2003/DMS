using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using Google.Apis.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.CommonModel;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.EmailModel;
using Project.Model.Model.FileUploadModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.EncryptManager;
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
    public class DocumentTransferService(IUnitOfWork unitOfWork, ILogger<DocumentTransferService> logger, IDocumentStatusManager documentStatusManager, 
        IDocumentShareService documentShareService, IDocumentProcessService documentProcessService, 
        IDocumentTrackingBookService documentTrackingBookService, IFileService fileService, IEncryptService encryptService, IMapper mapper) : IDocumentTransferService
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
                            DocumentId = (int)documentTransfer.DocumentId,
                            OrganizationId = orgId,
                            OrganizationSenderId = (int)documentTransfer.OrganizationSenderId,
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
                    var receivers = new List<ReceiverInfoDto>();
                    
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
                            receivers.Add(new ReceiverInfoDto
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
                            receivers.Add(new ReceiverInfoDto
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
                            receivers.Add(new ReceiverInfoDto
                            {
                                Type = "user",
                                OrganizationId = u.OrganizationId,
                                OrganizationNames = org?.Name,
                                UserId = u.Id,
                                UserNames = u.FullName
                            });
                        }
                    }
                    // Nếu document có độ mật khác Normal, mã hóa tất cả file uploads
                    if (documentDetails.Security != SecurityLevel.Normal)
                    {
                        var fileUploads = await unitOfWork.FileUploadRepository
                            .GetQuery(f => f.DocumentId == documentDetails.Id)
                            .ToListAsync();

                        foreach (var fileUpload in fileUploads)
                        {
                            try
                            {
                                // Nếu file chưa được mã hóa, thực hiện mã hóa
                                if (!fileUpload.IsEncryptedFile)
                                {
                                    // Download file gốc từ blob
                                    byte[] fileContent;
                                    if (string.IsNullOrEmpty(fileUpload.Path))
                                    {
                                        logger.LogWarning("File {FileId} has no path, skipping encryption", fileUpload.Id);
                                        continue;
                                    }

                                    fileContent = await fileService.DownloadEncryptedFileAsync(fileUpload.Path);

                                    // Tạo key mới và mã hóa
                                    var key = encryptService.GenerateKey();
                                    var keyString = encryptService.KeyToString(key);

                                    // Mã hóa nội dung file
                                    var encryptedBase64 = encryptService.EncryptToBase64(fileContent, key);
                                    var encryptedBytes = System.Text.Encoding.UTF8.GetBytes(encryptedBase64);

                                    // Mã hóa tên file
                                    var encryptedFileName = encryptService.EncryptToBase64(System.Text.Encoding.UTF8.GetBytes(fileUpload.EncryptedFileName), key);

                                    // Lưu file đã mã hóa lên blob mới
                                    var newEncryptedPath = await fileService.SaveEncryptedFileToDiskAsync(encryptedBytes, fileUpload.EncryptedFileName);

                                    // Cập nhật thông tin file trong database
                                    fileUpload.Path = newEncryptedPath;
                                    fileUpload.IsEncryptedFile = true;
                                    fileUpload.EncryptedKey = keyString;
                                    fileUpload.EncryptedFileName = encryptedFileName;
                                    fileUpload.ModifiedDate = DateTime.UtcNow;

                                    unitOfWork.FileUploadRepository.Update(fileUpload);
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogError(ex, "Error encrypting file {FileId} for document {DocumentId}", fileUpload.Id, documentDetails.Id);
                                // Tiếp tục với file khác thay vì dừng toàn bộ quá trình
                            }
                        }

                        // Lưu thay đổi vào database
                        await unitOfWork.SaveChangesAsync();
                    }
                 

                    // Update status và lưu vào database
                    await documentStatusManager.UpdateStatusDocument((int)documentTransfer.DocumentId, DocumentStatus.Published);
                    
                    // Update DocumentTrackingBook với PublishDate và Receivers
                    var updateModel = new DocumentTrackingBookUpdateModel
                    {
                        DocumentId = (int)documentTransfer.DocumentId,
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
                
                // Apply ordering by CreatedDate desc and pagination
                var totalCount = await query.CountAsync();
                var documentTransfers = await query
                    .OrderByDescending(d => d.CreatedDate)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Include(dt => dt.Documents)
                    .ToListAsync();

                if (documentTransfers == null || !documentTransfers.Any())
                {
                    return Result<List<DocumentTransferViewModel>>.Failure("No document transfers found");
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
                    
                    // Kiểm tra cấp độ mật và quyền truy cập
                    bool isConfidential = document?.Security != SecurityLevel.Normal;

                    
                    // Get File view URLs - ẩn ViewUrl nếu là tài liệu mật và không có quyền
                    var filePaths = new List<string>();
                    if (document?.FileUploads != null && !isConfidential )
                    {
                        foreach (var file in document.FileUploads)
                        {
                            try
                            {
                                var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                                var viewUrl = fileUrlView?.Data?.ToString() ?? string.Empty;
                                if (!string.IsNullOrEmpty(viewUrl))
                                {
                                    filePaths.Add(viewUrl);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error nhưng không dừng việc xử lý các file khác
                                logger.LogWarning("Error generating view URL for file {FileId}: {Error}", file.Id, ex.Message);
                            }
                        }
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
                        UrgencyLevel = document?.Urgency ?? UrgencyLevel.Normal,

                        SecurityLevel = document?.Security ?? SecurityLevel.Normal,
                        
                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,
                        TransferId = transfer.Id,
                        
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

        

        public async Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int workflowId, int created)
        {
            logger.LogInformation("Starting to accept document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
            try
            {
                // Check if the document transfer exists
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(d => d.Id == documentTransferId)
                    .Include(d => d.Documents)
                    .FirstOrDefaultAsync();
                if (documentTransfer == null)
                {
                    return Result<bool>.Failure("Document transfer not found");
                }
                // Check if the document is exists
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentTransfer.DocumentId)
                    .Include(d => d.FileUploads)
                    .FirstOrDefaultAsync();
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
                    DocumentTransferId = documentTransferId,
                    DocumentName = document.DocumentName,
                    Status = DocumentStatus.Create
                    
                };
                unitOfWork.DocumentRepository.Add(documentArrive);  
                await unitOfWork.SaveChangesAsync(); // Save document first to get the ID
               
                // Copy all file uploads from the original document to the new document
                if (document.FileUploads.Any())
                {
                    var fileUploadsToCopy = document.FileUploads.ToList(); // Create a copy of the collection
                    foreach (var fileUpload in fileUploadsToCopy)
                    {
                        await CopyExistingFile(documentArrive.Id, fileUpload, created);
                    }
                }

                documentTransfer.Status = DocumentTransferStatus.Accepted;
                unitOfWork.DocumentTransferRepository.Update(documentTransfer);
                await unitOfWork.SaveChangesAsync(); // Save file uploads and updated transfer status

                logger.LogInformation("Successfully accepted document transfer {TransferId} by user {CreatedBy}, created document {DocumentId}", documentTransferId, created, documentArrive.Id);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document transfer {TransferId} by user {CreatedBy}", documentTransferId, created);
                return Result<bool>.Failure($"Error when accepting document transfer: {ex.Message}");
            }
        }
       

        private async Task CopyExistingFile(int newDocumentId, FileUpload existingFile, int userId)
        {
            try
            {
                    string newBlobPath;
                    var fileContent = await fileService.DownloadEncryptedFileAsync(existingFile.Path);
                    newBlobPath = await fileService.SaveUnEncryptedFileToDiskAsync(fileContent, existingFile.Path);

                // Create new FileUpload record với trạng thái mã hóa giống file gốc
                var newFileUpload = new FileUpload
                {
                    DocumentId = newDocumentId,
                    Version = existingFile.Version,
                    Path = newBlobPath,
                    FileSize = existingFile.FileSize,
                    IsEncryptedFile = existingFile.IsEncryptedFile, // Giữ nguyên trạng thái mã hóa
                    EncryptedKey = existingFile.EncryptedKey, // Copy key nếu có
                    EncryptedFileName = existingFile.EncryptedFileName, // Copy tên file đã mã hóa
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
                    existingFile.EncryptedFileName, newDocumentId);
                throw;
            }
        }
        public async Task<Result<DocumentTransferDetailViewModel>> GetInforDocumentToStoreTrackingBook(int documentId, int userId)
        {
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == documentId)
                    .Include(d => d.DocumentTrackingBooks)
                    .Where(d => d.DocumentTransfer.Id == d.DocumentTransferId).FirstOrDefaultAsync();
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery(dt => dt.Id == document.DocumentTransferId  && dt.Status == DocumentTransferStatus.Accepted)
                    .FirstOrDefaultAsync();
        
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == documentTransfer.DocumentId && !dtb.IsDeleted)
                    .Include(dtb => dtb.TrackingBook)
                    .FirstOrDefaultAsync();

                var trackingBookName = await unitOfWork.DocumentTrackingBookRepository
                    .GetQuery(dtb => dtb.DocumentId == documentId)
                    .Select(dtb => dtb.TrackingBook.Name)
                    .FirstOrDefaultAsync();
              
                int organizationSenderId = documentTransfer?.OrganizationSenderId ?? 0;
                var viewModel = new DocumentTransferDetailViewModel
                {
                    DocumentId = documentId,
                    ValueReferenceNumber = documentTrackingBook?.ValueReferenceNumber,
                    Signer = documentTransfer?.Signer,
                    NumberPage = documentTrackingBook?.NumberPage ?? 0,
                    CreatedBy = documentTrackingBook?.CreatedBy,
                    SymbolNumber = unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == documentId).Select(dtb => dtb.SymbolNumber).FirstOrDefault(),
                    TrackingBookName = trackingBookName,
                    PublishDate = documentTrackingBook?.PublishDate != null ? (DateTimeOffset)documentTrackingBook.PublishDate : null,
                    OrganizationSenderName = organizationSenderId > 0 ? await unitOfWork.OrganizationRepository.GetQuery(o => o.Id == organizationSenderId).Select(o => o.Name).FirstOrDefaultAsync() : null,
                    ReceiverGroups = new List<ReceiverGroupViewModel>()
                };


                // Parse ReceiversInfor và nhóm theo đơn vị/phòng ban
                if (documentTrackingBook != null && !string.IsNullOrWhiteSpace(documentTrackingBook.ReceiversInfor))
                {
                    try
                    {
                        var receivers = JsonConvert.DeserializeObject<List<ReceiverInfoDto>>(documentTrackingBook.ReceiversInfor) ?? new List<ReceiverInfoDto>();

                        // Nhóm theo Organization trước
                        var orgGroups = receivers
                            .GroupBy(r => new { OrgId = r.OrganizationId, OrgName = r.OrganizationNames })
                            .Select(g => new ReceiverGroupViewModel
                            {
                                OrganizationId = g.Key.OrgId,
                                OrganizationNames = g.Key.OrgName,
                                // Departments trong tổ chức
                                Departments = g.Where(r => r.Type == "department" && r.DepartmentId.HasValue)
                                               .GroupBy(r => new { DeptId = r.DepartmentId!.Value, DeptName = r.DepartmentNames })
                                               .Select(dg => new DepartmentGroupViewModel
                                               {
                                                   OrganizationId = g.Key.OrgId,
                                                   OrganizationNames = g.Key.OrgName,
                                                   DepartmentId = dg.Key.DeptId,
                                                   DepartmentNames = dg.Key.DeptName,
                                                   Users = dg.SelectMany(r => receivers
                                                       .Where(u => u.Type == "user" && u.DepartmentId == dg.Key.DeptId)
                                                       .GroupBy(u => new { u.UserId, u.UserNames, u.DepartmentId, u.DepartmentNames, u.OrganizationId, u.OrganizationNames })
                                                       .Select(ug => new UserReceiverViewModel
                                                       {
                                                           UserId = ug.Key.UserId ?? 0,
                                                           UserNames = ug.Key.UserNames,
                                                           DepartmentId = ug.Key.DepartmentId,
                                                           DepartmentNames = ug.Key.DepartmentNames,
                                                           OrganizationId = ug.Key.OrganizationId,
                                                           OrganizationNames = ug.Key.OrganizationNames
                                                       }))
                                                       .ToList()
                                               })
                                               .ToList(),
                                // Users đích danh thuộc tổ chức nhưng không thuộc department được liệt kê riêng
                                Users = g.Where(r => r.Type == "user")
                                         .GroupBy(u => new { u.UserId, u.UserNames, u.DepartmentId, u.DepartmentNames, u.OrganizationId, u.OrganizationNames })
                                         .Select(ug => new UserReceiverViewModel
                                         {
                                             UserId = ug.Key.UserId ?? 0,
                                             UserNames = ug.Key.UserNames,
                                             DepartmentId = ug.Key.DepartmentId,
                                             DepartmentNames = ug.Key.DepartmentNames,
                                             OrganizationId = ug.Key.OrganizationId,
                                             OrganizationNames = ug.Key.OrganizationNames
                                         })
                                         .ToList()
                            })
                            .ToList();

                        viewModel.ReceiverGroups = orgGroups;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Failed to parse or group ReceiversInfor for document {DocumentId}", documentId);
                        viewModel.ReceiverGroups = new List<ReceiverGroupViewModel>();
                    }
                }

                return Result<DocumentTransferDetailViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentTransferDetailViewModel>.Failure($"Error when fetching data of infor document to store tracking book: {ex.Message}");
            }
        }

        public async Task<Result<DocumentShareViewModel>> GetDetailDocumentTransfer(int documentId, int userId)
        {
            logger.LogInformation("Getting document by ID {DocumentId}", documentId);
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.Organization)
                    .Include(d => d.Category)
                    .Include(d => d.Department)
                    .Include(d => d.FileUploads)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == documentId);

                if (document == null)
                {
                    return Result<DocumentShareViewModel>.Failure($"Không tìm thấy công văn {documentId}");
                }

                // Xử lý file uploads
                bool isConfidential = document.Security != SecurityLevel.Normal;

                var fileUploadViewModels = new List<FileUploadViewModel>();
                foreach (var file in document.FileUploads)
                {
                    try
                    {
                        // Lấy tên file
                        string fileName = file.IsEncryptedFile
                            ? (await fileService.DownloadDecryptedFileAsync(file, (EncryptionService)encryptService)).fileName ?? file.EncryptedFileName
                            : file.EncryptedFileName;

                        // Kiểm tra quyền download dựa trên cấp độ mật
                        bool canDownload = !isConfidential;
                        string fileUrlView = "";

                        if (canDownload)
                        {
                            var fileUrlResult = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                            fileUrlView = fileUrlResult?.Data?.ToString() ?? "";
                        }

                        fileUploadViewModels.Add(new FileUploadViewModel
                        {
                            Id = file.Id,
                            FileName = fileName,
                            FileSize = file.FileSize,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                            ViewUrl = fileUrlView,
                            CanDownload = canDownload
                        });
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Error processing file {FileId} for document {DocumentId}", file.Id, documentId);
                        continue;
                    }
                }
                document.ProcessingEndDate = null;
                document.Department = null;


                // Map sang DocumentShareViewModel
                var documentShareViewModel = new DocumentShareViewModel
                {
                    Id = document.Id,
                    IsViewable = true,
                    IsEditable = true,
                    IsDeletable = true,
                    CreatedDate = document.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                    Status = (DocumentShareStatus?)document.Status,
                    DocumentDetail = mapper.Map<DocumentViewModel>(document),
                };

                // Set FileUploads vào DocumentDetail
                documentShareViewModel.DocumentDetail.FileUploads = fileUploadViewModels;
                documentShareViewModel.DocumentDetail.CreatedDate = null;



                logger.LogInformation("Successfully retrieved document {DocumentId}", documentId);
                return Result<DocumentShareViewModel>.Success(documentShareViewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document {DocumentId}", documentId);
                return Result<DocumentShareViewModel>.Failure($"Lỗi: {ex.Message}");
            }

        }
    }
}
