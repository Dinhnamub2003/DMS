using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.FilterModel;
using Project.Model.Model.UserModel;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Document = Project.Data.Entity.Document;

namespace Project.Service.Service.DocumentManager
{
    public class DocumentGoService(
       IUnitOfWork unitOfWork,
       IMapper mapper,
       IEncryptService encryptService,
       IFileService fileService,
       DocumentModelValidator documentModelValidator,
       DocumentUpdateModelValidator documentUpdateModelValidator,
       ILogger<DocumentGoService> logger,
       INotificationService notificationService) : IDocumentGoService
    {
        public async Task<Result<Document>> AddDocumentAsync(DocumentGoAddModel model, int userId)
        {
            logger.LogInformation("Starting to add document for user {UserId}", userId);
            try
            {
                // 1. Validate
                var validationResult = await documentModelValidator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return Result<Document>.Failure(errors);
                }
        
                // 2. Tạo hoặc cập nhật
               
                 var document = new Document
                    {
                        CreatedBy = userId,
                        Summary = model.Summary,
                        ProcessingContent = model.ProcessingContent,
                        Urgency = model.Urgency,
                        Type = DocumentType.OutgoingDocument,
                        ProcessingEndDate = model.ProcessingEndDate,
                        CategoryId = model.CategoryId,
                        DeptId = model.DeptId,
                        OrganizationId = model.OrganizationId,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        WorkflowId = model.WorkflowId,
                        Status = DocumentStatus.Create,
                        DocumentName = GetFileNameWithoutExtension(model.Files.First().FileName),
                    };

                    unitOfWork.DocumentRepository.Add(document);
                    await unitOfWork.SaveChangesAsync();

                // 3. Upload files
                if (model.Files != null)
                {
                    foreach (var file in model.Files)
                    {
                        await HandleFileUploadUnEncrypt(document, file, isRelated: false,userId);
                    }
                }

                if (model.RelatedFiles != null)
                {
                    foreach (var file in model.RelatedFiles)
                    {
                        await HandleFileUploadUnEncrypt(document, file, isRelated: true,userId);
                    }
                }

                await unitOfWork.SaveChangesAsync();

                await notificationService.CreateNotificationAsync(
                    userId,
                    NotificationType.DocumentCreate,
                    $"Công văn mới đã được tạo: {model.Summary}",
                    userId,
                    document.Id,
                    "Document"
                );


                logger.LogInformation("Successfully added document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<Document>.Success(document);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding document for user {UserId}", userId);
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
                await unitOfWork.SaveChangesAsync();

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


        public async Task<Result<bool>> DeleteDocument(int documentId, int userId)
        {
            logger.LogInformation("Starting to delete document {DocumentId}", documentId);
            try
            {
                // 1. Lấy document
                var document = await unitOfWork.DocumentRepository
                    .GetQuery()
                    .Include(d => d.FileUploads)
                    .FirstOrDefaultAsync(d => d.Id == documentId && !d.IsDeleted && d.CreatedBy == userId);

                if (document == null)
                    return Result<bool>.Failure("Không tìm thấy công văn.");

                // 2. Lấy danh sách file path từ các file đính kèm
                var blobNames = document.FileUploads?
                    .Where(f => !f.IsDeleted && !string.IsNullOrEmpty(f.Path))
                    .Select(f => f.Path)
                    .ToList() ?? new List<string>();

                // 3. Xóa file khỏi Azure Blob Storage
                var deleteResult = await fileService.DeleteMultipleFilesFromBlobAsync(blobNames, userId);
                if (!deleteResult.IsSuccess)
                    return Result<bool>.Failure($"Xóa file thất bại: {deleteResult.Error}");

                // 4. Soft-delete document và các file đính kèm
                document.IsDeleted = true;
                document.DeleteAt = DateTime.Now;

                if (document.FileUploads != null)
                {
                    foreach (var file in document.FileUploads)
                    {
                        file.IsDeleted = true;
                        file.DeleteAt = DateTime.Now;
                    }
                }

                unitOfWork.DocumentRepository.Update(document);
                await unitOfWork.SaveChangesAsync();

  
                await notificationService.CreateNotificationAsync(
                        document.CreatedBy,
                        NotificationType.DocumentDelete,
                        $"Công văn đã bị xóa: {document.Summary}",
                        document.CreatedBy,
                        document.Id,
                        "Document"
                    );

                logger.LogInformation("Successfully deleted document {DocumentId}", documentId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting document {DocumentId}", documentId);
                return Result<bool>.Failure($"Xóa công văn thất bại: {ex.Message}");
            }
        }
    

        public async Task<Result<DocumentShareViewModel>> GetDocumentById(int documentId)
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
                var fileUploadViewModels = new List<FileUploadViewModel>();
                foreach (var file in document.FileUploads)
                {
                    try
                    {
                        string fileName = null;
                        byte[] decryptedContent = null;
                        string contentType = null;
                        if (file.IsEncryptedFile)
                        {
                             (decryptedContent, contentType, fileName) = await fileService.DownloadDecryptedFileAsync(file, (EncryptionService)encryptService);
                        }
                        else
                        {
                            fileName = file.EncryptedFileName;
                        }

                        var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                        
                        fileUploadViewModels.Add(new FileUploadViewModel
                        {
                            Id = file.Id,
                            FileName = fileName,
                            FileSize = file.FileSize,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                            ViewUrl = fileUrlView.Data.ToString()
                        });
                    }
                    catch (Exception ex)
                    {
                        return Result<DocumentShareViewModel>.Failure($"Error when view file upload: {ex.Message}");
                    }
                }

                // Map sang DocumentShareViewModel
                var documentShareViewModel = new DocumentShareViewModel
                {
                    Id = document.Id,
                    IsViewable = true,
                    IsEditable = true,
                    IsDeletable = true,
                    CreatedDate = document.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                    Status = (DocumentShareStatus?)document.Status,
                    DocumentDetail = mapper.Map<DocumentGoViewModel>(document),
           

                };
                
                // Set FileUploads vào DocumentDetail
                documentShareViewModel.DocumentDetail.FileUploads = fileUploadViewModels;

                logger.LogInformation("Successfully retrieved document {DocumentId}", documentId);
                return Result<DocumentShareViewModel>.Success(documentShareViewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document {DocumentId}", documentId);
                return Result<DocumentShareViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }


        public async Task<Result<bool>> UpdateDocumentAsync(DocumentGoUpdateModel document, int userId)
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
                    .FirstOrDefaultAsync(d => d.Id == document.Id && !d.IsDeleted && d.CreatedBy == userId);
                if (existingDocument == null)
                {
                    return Result<bool>.Failure("Không tìm thấy công văn.");
                }

                if(document.FileUploadUpdate != null && document.FileUploadUpdate.Count > 0)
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
                if(document.Security == null)
                {
                    return Result<bool>.Failure("Security không được bỏ trống");
                }
                
                // 4. Cập nhật thông tin
                existingDocument.Summary = document.Summary;
                existingDocument.ProcessingContent = document.ProcessingContent;
                existingDocument.Urgency = document.Urgency;
                existingDocument.Security = (SecurityLevel)document.Security;
                existingDocument.ProcessingEndDate = document.ProcessingEndDate;
                existingDocument.CategoryId = document.CategoryId;
                existingDocument.DeptId = document.DeptId;
                existingDocument.OrganizationId = document.OrganizationId;
                existingDocument.ModifiedDate = DateTime.Now;
                unitOfWork.DocumentRepository.Update(existingDocument);

                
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

                await unitOfWork.SaveChangesAsync();

            if(existingDocument.Id != 0)
            {
                await notificationService.CreateNotificationAsync(
                    userId,
                    NotificationType.DocumentUpdate,
                    $"Công văn đã được cập nhật: {document.Summary}",
                    userId,
                    existingDocument.Id,
                    "Document"
                );
                await unitOfWork.SaveChangesAsync();
               }
                logger.LogInformation("Successfully updated document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Failure($"Lỗi khi cập nhật công văn: {ex.Message}");
            }
        }


        public async Task<Result<PaginatedList<DocumentGoListModel>>> GetAllDocumentGoCreated(DocumentFilterModel filter, int userId)
        {
            logger.LogInformation("Getting all documents created by user {CreatedBy}, page {PageIndex}, size {PageSize}", filter.CreatedBy, filter.PageIndex, filter.PageSize);
            try
            {
                // Query từ DocumentTrackingBook để lấy các document đã được thêm vào sổ
                var query = unitOfWork.DocumentRepository.GetQuery(dtb => !dtb.IsDeleted)
                    .Include(d => d.DocumentTrackingBooks)
                    .Include(d => d.FileUploads)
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
                var viewModels = new List<DocumentGoListModel>();
                int sequenceNumber = (filter.PageIndex - 1) * filter.PageSize + 1;

                foreach (var dtb in documentTrackingBooks)
                {
                    // Get file paths
                    var filePaths = "";
                    if (dtb?.FileUploads != null && dtb.FileUploads.Any())
                    {
                        try
                        {
                            var previewUrls = new List<string>();
                            foreach (var file in dtb.FileUploads)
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

                    var viewModel = new DocumentGoListModel
                    {
                        // Trích yếu (từ Document)
                        Summary = dtb?.Summary,
                        
                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = dtb.DocumentTrackingBooks.Select(d => d.ValueReferenceNumber).FirstOrDefault(),
                        
                        // Ngày ban hành (từ DocumentTrackingBook)
                        PublishDate = dtb.DocumentTrackingBooks.Select(d => d.PublishDate).FirstOrDefault(),
                        
                        // Ngày soạn thảo (từ Document)
                        CreatedDate = dtb.CreatedDate,
                        
                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,
                        DocumentId = dtb.Id,
                        DepartmentId = dtb.DeptId,
                        DepartmentName = dtb.Department?.Name ?? "Không xác định",   
                    };

                    viewModels.Add(viewModel);
                }

                // Create paginated result
                var paginatedResult = new PaginatedList<DocumentGoListModel>(
                    viewModels,
                    totalCount,
                    filter.PageIndex,
                    filter.PageSize
                );

                logger.LogInformation("Successfully searched documents for user {CreatedBy}, found {Count} results", filter.CreatedBy, paginatedResult.Count);
                return Result<PaginatedList<DocumentGoListModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents created by user {CreatedBy}", filter.CreatedBy);
                return Result<PaginatedList<DocumentGoListModel>>.Failure($"Lỗi khi lấy danh sách văn bản đã xử lý: {ex.Message}");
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

