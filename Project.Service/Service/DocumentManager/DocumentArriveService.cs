using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using Newtonsoft.Json;
using Project.Model.Model.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentManager
{
    public class DocumentArriveService(IUnitOfWork unitOfWork,
        DocumentArriveModelValidator documentModelValidator,
        IMapper mapper,
       IEncryptService encryptService,
       IFileService fileService,
       ILogger<DocumentArriveService> logger,
       INotificationService notificationService) : IDocumentArriveService
    {
        public async Task<Result<Document>> StoreDocumentArrive(DocumentArriveAddModel model, int userId)
        {
            logger.LogInformation("Starting to store document arrive for user {UserId}", userId);
            try
            {
                // 1. Validate input
                var validationResult = await documentModelValidator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return Result<Document>.Failure(errors);
                }


                // 2. Tạo document mới
                var document = new Document
                {
                    CreatedBy = userId,
                    Summary = model.Summary,
                    ProcessingContent = model.ProcessingContent,
                    Urgency = model.Urgency,
                    Security = model.Security,
                    Type = DocumentType.IncommingDocument,
                    ProcessingEndDate = model.ProcessingEndDate,
                    CategoryId = model.CategoryId,
                    DeptId = model.DeptId,
                    OrganizationId = model.OrganizationId,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    WorkflowId = model.WorkflowId,
                    Status = DocumentStatus.Create,
                    DocumentName = GetFileNameWithoutExtension(model.Files.First().FileName)
                };

                unitOfWork.DocumentRepository.Add(document);
                await unitOfWork.SaveChangesAsync();

                if(document.Security == SecurityLevel.Confidential || document.Security == SecurityLevel.Secret)
                {
                    if (model.Files != null)
                    {
                        foreach (var file in model.Files)
                        {
                            await HandleFileUpload(document, file, isRelated: false, userId);
                        }
                    }
                    if (model.RelatedFiles != null)
                    {
                        foreach (var file in model.RelatedFiles)
                        {
                            await HandleFileUpload(document, file, isRelated: true, userId);
                        }
                    }
                }
                else
                {
                    if (model.Files != null)
                    {
                        foreach (var file in model.Files)
                        {
                            await HandleFileUploadUnEncrypt(document, file, isRelated: false, userId);
                        }
                    }
                    if (model.RelatedFiles != null)
                    {
                        foreach (var file in model.RelatedFiles)
                        {
                            await HandleFileUploadUnEncrypt(document, file, isRelated: true, userId);
                        }
                    }
                }
                    
               
                    // 5. Lưu DB
                    await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully stored document arrive {DocumentId} for user {UserId}", document.Id, userId);
                return Result<Document>.Success(document);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error storing document arrive for user {UserId}", userId);
                return Result<Document>.Failure($"Lỗi: {ex.Message}");
            }
        }
        public async Task HandleFileUpload(Document document, IFormFile file, bool isRelated, int userId)
        {
            // Sinh key và chuyển sang string
            var key = encryptService.GenerateKey();
            var keyString = encryptService.KeyToString(key);

            // Đọc file
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var contentBytes = ms.ToArray();

            // Mã hóa nội dung
            var encryptedBase64 = encryptService.EncryptToBase64(contentBytes, key);
            var encryptedBytes = Encoding.UTF8.GetBytes(encryptedBase64);

            // Mã hóa tên file
            var encryptedFileName = encryptService.EncryptToBase64(Encoding.UTF8.GetBytes(file.FileName), key);

            // Upload lên Azure Blob
            var filePath = await fileService.SaveEncryptedFileToDiskAsync(encryptedBytes, file.FileName);

            // Tạo entity
            var fileUpload = new FileUpload
            {
                DocumentId = document.Id,
                Version = "1.0",
                Path = filePath,
                FileSize = file.Length,
                IsEncryptedFile = true,
                EncryptedKey = keyString,
                EncryptedFileName = encryptedFileName,
                IsRelatedDoc = isRelated,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                CreatedBy = userId
            };

            unitOfWork.FileUploadRepository.Add(fileUpload);
        }

        public async Task HandleFileUploadUnEncrypt(Document document, IFormFile file, bool isRelated, int userId)
        {
            // Sinh key và chuyển sang string
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var contentBytes = ms.ToArray();


            var filePath = await fileService.SaveUnEncryptedFileToDiskAsync(contentBytes, file.FileName);

          

            // Tạo entity
            var fileUpload = new FileUpload
            {
                DocumentId = document.Id,
                Version = "1.0",
                Path = filePath,
                FileSize = file.Length,
                IsEncryptedFile = false,
                EncryptedKey = "",
                EncryptedFileName = filePath,
                IsRelatedDoc = isRelated,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                CreatedBy = userId
            };

            unitOfWork.FileUploadRepository.Add(fileUpload);
        }

        private async Task<string> GetOrganizationNameAsync(int organizationId)
        {
            if (organizationId <= 0) return "";
            
            try
            {
                var organization = await unitOfWork.OrganizationRepository.GetByIdAsync(organizationId);
                return organization?.Name ?? "";
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Error getting organization name for ID {OrganizationId}", organizationId);
                return "";
            }
        }

        public async Task<Result<DocumentArriveDetailViewModel>> GetDocumentById(int documentId, int userId)
        {
            logger.LogInformation("Getting document arrive by ID {DocumentId}", documentId);
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.FileUploads)
                    .Include(d => d.Department)
                    .Include(d => d.DocumentTrackingBooks)
                    .ThenInclude(dtb => dtb.TrackingBook)
                    .ThenInclude(tb => tb.TrackingBookNumbers)
                    .Include(d => d.Category)
                    .FirstOrDefaultAsync(d => d.Id == documentId);

                if (document == null)
                {
                    return Result<DocumentArriveDetailViewModel>.Failure("Không tìm thấy công văn");
                }

                // Lấy thông tin user
                var user = await unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return Result<DocumentArriveDetailViewModel>.Failure("Không tìm thấy người dùng");
                }

                // Kiểm tra cấp độ mật
                bool isConfidential = document.Security != SecurityLevel.Normal;
                
                var completeHistory = await GenerateCompleteHistoryAsync(documentId, userId);
                var fileUploadViewModels = new List<FileUploadViewModel>();

                // Xử lý từng file upload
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

                // Map DocumentViewModel và gán FileUploads đã được populate
                var documentViewModel = mapper.Map<DocumentViewModel>(document);
                documentViewModel.FileUploads = fileUploadViewModels;

      
           

                var viewModel = new DocumentArriveDetailViewModel
                {
                    // STT từ TrackingBookNumber
                    STT = document.DocumentTrackingBooks?
                        .SelectMany(dtb => dtb.TrackingBook?.TrackingBookNumbers ?? new List<TrackingBookNumber>())
                        .Select(tbn => tbn.Number)
                        .FirstOrDefault() ?? 0,

                    // Số ký hiệu (từ DocumentTrackingBook)
                    SymbolNumber = document.DocumentTrackingBooks?.Select(d => d.SymbolNumber).FirstOrDefault(),

                    ArriveDate = document.DocumentTrackingBooks.Select(d => d.ArriveDate).FirstOrDefault(),

                    DocumentDetail = documentViewModel,

                    UserId = userId,

                    DocumentHistory = completeHistory
                };

                logger.LogInformation("Successfully retrieved document arrive {DocumentId}", documentId);
                return Result<DocumentArriveDetailViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document arrive {DocumentId}", documentId);
                return Result<DocumentArriveDetailViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }


        private async Task<List<DocumentHistoryModel>> GenerateCompleteHistoryAsync(int documentId, int userId)
        {
            try
            {
                var completeHistory = new List<DocumentHistoryModel>();

                // Lấy organization của user hiện tại
                var currentUser = await unitOfWork.AppUserRepository.GetQuery(u => u.Id == userId)
                    .Include(u => u.Organization)
                    .FirstOrDefaultAsync();
                
                if (currentUser?.Organization == null)
                {
                    logger.LogWarning("User {UserId} does not belong to any organization", userId);
                    return completeHistory;
                }

                var userOrganizationId = currentUser.Organization.Id;

                // Left join từ DocumentShare sang DocumentProcess theo DocumentId
                // Chỉ lấy lịch sử trong organization của user hiện tại
                var documentProcesses = await unitOfWork.DocumentShareRepository.GetQuery()
                    .GroupJoin(
                        unitOfWork.DocumentProcessRepository.GetQuery(),
                        ds => ds.Id,
                        dp => dp.DocumentShareId,
                        (ds, dps) => new { DocumentShare = ds, DocumentProcesses = dps }
                    )
                    .SelectMany(
                        x => x.DocumentProcesses.DefaultIfEmpty(),
                        (x, dp) => new { DocumentShare = x.DocumentShare, DocumentProcess = dp }
                    )
                    .Where(x => x.DocumentShare.DocumentId == documentId && 
                               !x.DocumentShare.IsDeleted &&
                               x.DocumentShare.User.OrganizationId == userOrganizationId)
                    .OrderByDescending(x => x.DocumentProcess.Id)
                    .ToListAsync();

                foreach (var item in documentProcesses)
                {
                    // Thêm thông tin từ DocumentShare
                    var shareStatus = item.DocumentShare.Status;

                    string processActionText = null;
                    if (item.DocumentProcess.Status != null)
                    {
                        var processText = item.DocumentProcess.Status switch
                        {
                            ProcessStatus.Accepted => "Đã trình công văn lên",
                            ProcessStatus.Rejected => "Đã trả công văn về",
                            //ProcessStatus.Signed => "Đã ký công văn",
                            ProcessStatus.Publish => "Đã ban hành công văn",
                            ProcessStatus.Assign => "Đã ủy quyền cho",
                        };
                        processActionText = $"{processText} {item.DocumentProcess.TargetName}";
                    }

                    string request = null;
                    if (item.DocumentProcess.Request != null)
                    {
                        request = item.DocumentProcess.Request.ToString();
                    }

                    completeHistory.Add(new DocumentHistoryModel
                    {
                        Id = item.DocumentShare.Id,
                        Status = item.DocumentShare.Status,
                        Date = item.DocumentShare.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss"),
                        Action = processActionText,
                        Request = request,
                        UserName = item.DocumentProcess.UserName,
                        TargetName = item.DocumentProcess.TargetName
                    });
                }

                // 3. Sắp xếp theo thời gian
                return completeHistory.OrderByDescending(h => h.Id).ToList();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating complete history for document {DocumentId}", documentId);
                return new List<DocumentHistoryModel>();
            }
        }
        public async Task<Result<List<DocumentArriveListViewModel>>> GetAllDocumentArriveByCreated(DocumentFilterModel filter, int userId)
        {
            logger.LogInformation("Getting all documents created by user {CreatedBy}, page {PageIndex}, size {PageSize}", filter.CreatedBy, filter.PageIndex, filter.PageSize);
            try
            {
                // Query từ DocumentTrackingBook để lấy các document đã được thêm vào sổ
                var query = unitOfWork.DocumentRepository.GetQuery(dtb => !dtb.IsDeleted)
                    .Include(d => d.DocumentTrackingBooks)
                        .ThenInclude(dtb => dtb.TrackingBook)
                            .ThenInclude(tb => tb.TrackingBookNumbers)
                    .Include(d => d.FileUploads)
                    .Include(d => d.DocumentTransfer)
                    .Include(d => d.Department) // Include Department
                    .Where(dtb => dtb.CreatedBy == userId);

                // Apply filters
                if (!string.IsNullOrWhiteSpace(filter.Summary))
                    query = query.Where(dtb => dtb.Summary.Contains(filter.Summary));

                if (filter.FromDate.HasValue)
                    query = query.Where(dtb => dtb.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(dtb => dtb.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(dtb => dtb.CategoryId == filter.Category);

                if (filter.Status.HasValue)
                    query = query.Where(dtb => dtb.Status == filter.Status);

                if (filter.Type.HasValue)
                    query = query.Where(dtb => dtb.Type == filter.Type);

                // Get total count for pagination
                var totalCount = await query.CountAsync();

                // Apply pagination
                var documentTrackingBooks = await query
                    .OrderByDescending(dtb => dtb.CreatedDate)
                    .Skip((filter.PageIndex - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync();

                // Convert to ViewModel
                var viewModels = new List<DocumentArriveListViewModel>();

                foreach (var dtb in documentTrackingBooks)
                {
                    // Get file paths
                    var filePaths = "";
                    if (dtb?.FileUploads != null && dtb.FileUploads.Any())
                    {
                        try
                        {
                            var previewUrls = new List<string>();
                            foreach (var file in dtb.FileUploads.Where(f => !f.IsRelatedDoc))
                            {
                                var previewUrlResult = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                                if (previewUrlResult.IsSuccess && !string.IsNullOrEmpty(previewUrlResult.Data))
                                {
                                    previewUrls.Add(previewUrlResult.Data);
                                }
                            }
                            if (previewUrls.Any())
                            {
                                filePaths = string.Join(", ", previewUrls);
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning(ex, "Error generating file preview URLs for document {DocumentId}", dtb.Id);
                            // Fallback to direct paths if preview generation fails
                            filePaths = string.Join(", ", dtb.FileUploads.Select(f => f.Path));
                        }
                    }
                    var documentInDocumentTransfer = unitOfWork.DocumentTransferRepository.GetQuery()
                        .FirstOrDefault(dt => dt.Id == dtb.DocumentTransferId);
                    var viewModel = new DocumentArriveListViewModel
                    {
                        DocumentStatus = dtb?.Status,

                        TransferId = dtb?.DocumentTransferId,
                        // Trích yếu (từ Document)
                        Summary = dtb?.Summary,

                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                            .Where(dt => dt.DocumentId == (documentInDocumentTransfer != null ? documentInDocumentTransfer.DocumentId : dtb.Id))
                            .Select(dt => dt.ValueReferenceNumber)
                            .FirstOrDefaultAsync(),

                        // Ngày ban hành (từ DocumentTrackingBook)
                        PublishDate = dtb.DocumentTrackingBooks.Select(d => d.PublishDate).FirstOrDefault(),

                        // Ngày soạn thảo (từ Document)
                        CreatedDate = dtb.CreatedDate,
                        Security = dtb.Security,
                        Urgency = dtb.Urgency,

                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,
                        DocumentId = dtb.Id,
                        OrganizationSenderId = dtb.DocumentTransfer?.OrganizationSenderId ?? 0,
                        OrganizationSenderName = await GetOrganizationNameAsync(dtb.DocumentTransfer?.OrganizationSenderId ?? 0),
                        
                        // STT từ TrackingBookNumbers.Number
                        STT = dtb.DocumentTrackingBooks
                            .SelectMany(d => d.TrackingBook?.TrackingBookNumbers ?? new List<TrackingBookNumber>())
                            .Select(tbn => tbn.Number)
                            .FirstOrDefault(),

                    };

                    viewModels.Add(viewModel);
                }

                // Create paginated result
          
          
                return Result<List<DocumentArriveListViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents created by user {CreatedBy}", filter.CreatedBy);
                return Result<List<DocumentArriveListViewModel>>.Failure($"Lỗi khi lấy danh sách văn bản đã xử lý: {ex.Message}");
            }
        }
        public async Task<Result<bool>> UpdateDocumentArriveAsync(DocumentGoUpdateModel document, int userId)
        {
            logger.LogInformation("Starting to update document {DocumentId} for user {UserId}", document.Id, userId);
            try
            {
                // 1. Validate
                var validationResult = await documentUpdateModelValidator.ValidateAsync(document);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return Result<bool>.Failure(errors);
                }

                // 2. Lấy document hiện tại
                var existingDocument = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.FileUploads)
                    .FirstOrDefaultAsync(d => d.Id == document.Id && !d.IsDeleted);
                if (existingDocument == null)
                {
                    return Result<bool>.Failure("Không tìm thấy công văn.");
                }

                if (document.FileUploadUpdate != null && document.FileUploadUpdate.Count > 0)
                {

                    var allFilesInDb = existingDocument.FileUploads.Where(f => !f.IsDeleted).ToList();

                    // 3. Xác định file cần xóa
                    var filesToDelete = allFilesInDb
                      .Where(f => document.FileUploadUpdate.Contains(f.Id))
                      .Select(f => f.Path)
                      .ToList();

                    foreach (var file in filesToDelete)
                    {
                        // Xóa file trên Azure và trong DB
                        var deleteResult = await fileService.DeleteMultipleFilesFromBlobAsync(filesToDelete, userId);
                        if (!deleteResult.IsSuccess)
                            logger.LogWarning("Could not delete blob {BlobName}: {Error}", file, deleteResult.Errors.FirstOrDefault());
                    }
                }

                // 4. Cập nhật thông tin
                existingDocument.Summary = document.Summary;
                existingDocument.ProcessingContent = document.ProcessingContent;
                existingDocument.Urgency = document.Urgency;
                existingDocument.ProcessingEndDate = document.ProcessingEndDate;
                existingDocument.CategoryId = document.CategoryId;
                existingDocument.DeptId = document.DeptId;
                existingDocument.OrganizationId = document.OrganizationId;
                existingDocument.ModifiedDate = DateTime.Now;
                existingDocument.ModifiedBy = userId;

                if (existingDocument.Status != DocumentStatus.Processing || existingDocument.Status != DocumentStatus.Create)
                {
                    if (document.Security != null && document.Security != 0)
                    {
                        existingDocument.Security = (SecurityLevel)document.Security;
                    }
                }

                unitOfWork.DocumentRepository.Update(existingDocument);


               
                if (document.Security == SecurityLevel.Confidential || document.Security == SecurityLevel.Secret)
                {
                    if (document.Files != null)
                    {
                        foreach (var file in document.Files)
                        {
                            await HandleFileUpload(existingDocument, file, isRelated: false, userId);
                        }
                    }
                    if (document.RelatedFiles != null)
                    {
                        foreach (var file in document.RelatedFiles)
                        {
                            await HandleFileUpload(existingDocument, file, isRelated: true, userId);
                        }
                    }
                }
                else
                {
                    if (document.Files != null && document.Files.Any())
                    {
                        foreach (var file in document.Files)
                        {
                            await HandleFileUploadUnEncrypt(existingDocument, file, isRelated: false, userId);
                        }
                    }

                    // 7. Thêm file liên quan mới
                    if (document.RelatedFiles != null && document.RelatedFiles.Any())
                    {
                        foreach (var file in document.RelatedFiles)
                        {
                            await HandleFileUploadUnEncrypt(existingDocument, file, isRelated: true, userId);
                        }
                    }
                }
                await unitOfWork.SaveChangesAsync();


                logger.LogInformation("Successfully updated document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Failure($"Lỗi khi cập nhật công văn: {ex.Message}");
            }
        }
        private string GetFileNameWithoutExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return string.Empty;

            // Tìm vị trí dấu chấm cuối cùng (đuôi file)
            var lastDotIndex = fileName.LastIndexOf('.');

            // Nếu không có dấu chấm hoặc dấu chấm ở đầu, trả về tên file gốc
            if (lastDotIndex <= 0)
                return fileName;

            // Trả về phần tên file trước dấu chấm cuối cùng
            return fileName.Substring(0, lastDotIndex);
        }
    }
}
