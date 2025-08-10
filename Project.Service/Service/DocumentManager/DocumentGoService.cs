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
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.FilterModel;
using Project.Model.Model.UserModel;
using Project.Service.Service.DocumentHistoryManager;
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
                        SymbolNumber = "",
                        Security = SecurityLevel.Normal,
                        Location = LocationType.Go,
                        Type = DocumentType.OutgoingDocument,
                        ProcessingEndDate = model.ProcessingEndDate,
                        CategoryId = model.CategoryId,
                        DeptId = model.DeptId,
                        OrganizationId = model.OrganizationId,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        WorkflowId = model.WorkflowId,
                        Status = DocumentStatus.Create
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



        public async Task<Result<List<DocumentGoViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize)
        {
            logger.LogInformation("Getting all documents for user {UserId}, page {PageIndex}, size {PageSize}", userId, pageIndex, pageSize);
            try
            {
                var documents = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.Organization)
                    .Include(d => d.Category)
                    .Include(d => d.Department)
                    .Include(d => d.DocumentProcesses)
                    .Include(d => d.FileUploads)
                    .Include(d => d.User)
                    .Where(d => d.User.Id == userId)
                    .ToListAsync();
                var pageEntities = await PaginatedList<Document>.CreateAsync(
                    documents.AsQueryable(),
                    pageIndex,
                    pageSize
                );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<DocumentGoViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }
                var pageViewModels = new PaginatedList<DocumentGoViewModel>(
                    mapper.Map<List<DocumentGoViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );
               
                logger.LogInformation("Successfully retrieved {Count} documents for user {UserId}", pageViewModels.Count, userId);
                return Result<List<DocumentGoViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents for user {UserId}", userId);
                return Result<List<DocumentGoViewModel>>.Failure($"Lỗi khi lấy danh sách: {ex.Message}");
            }
        }

        public async Task<Result<DocumentGoViewModel>> GetDocumentById(int documentId)
        {
            logger.LogInformation("Getting document by ID {DocumentId}", documentId);
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.Organization)
                    .Include(d => d.Category)
                    .Include(d => d.Department)
                    .Include(d => d.DocumentProcesses)
                    .Include(d => d.FileUploads)
                    .Include(d => d.DocumentFeedbacks)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == documentId);
              
                if (document == null)
                {
                    return Result<DocumentGoViewModel>.Failure($"Không tìm thấy công văn {documentId}");

                }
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
                            CreatedDate = file.CreatedDate,
                            FileSize = file.FileSize,
                            ModifiedDate = file.ModifiedDate,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                            ViewUrl = fileUrlView.Data.ToString()
                        });
                    }
                    catch (Exception ex)
                    {
                        return  Result<DocumentGoViewModel>.Failure($"Error when view file upload: {ex.Message}");
                    }
                }

                var documentViewModel = mapper.Map<DocumentGoViewModel>(document);
                documentViewModel.FileUploads = fileUploadViewModels;

              
                logger.LogInformation("Successfully retrieved document {DocumentId}", documentId);
                return Result<DocumentGoViewModel>.Success(documentViewModel);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document {DocumentId}", documentId);
                return Result<DocumentGoViewModel>.Failure($"Lỗi: {ex.Message}");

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
                var allFilesInDb = await unitOfWork.FileUploadRepository.GetQuery()
                  .Where(f => f.DocumentId == document.Id && !f.IsDeleted)
                  .ToListAsync();
                // 3. Cập nhật thông tin
                existingDocument.Summary = document.Summary;
                existingDocument.ProcessingContent = document.ProcessingContent;
                existingDocument.Urgency = document.Urgency;
                existingDocument.ProcessingEndDate = document.ProcessingEndDate;
                existingDocument.CategoryId = document.CategoryId;
                existingDocument.DeptId = document.DeptId;
                existingDocument.OrganizationId = document.OrganizationId;
                existingDocument.ModifiedDate = DateTime.Now;
                unitOfWork.DocumentRepository.Update(existingDocument);

    
                if (document.Files != null)
                {
                    foreach (var file in document.Files)
                    {
                        var matchedFile = allFilesInDb.FirstOrDefault(f => f.EncryptedFileName == file.FileName && !f.IsRelatedDoc);
                        if (matchedFile != null)
                        {
                            await fileService.AddNewFileVersionAsync(matchedFile.Id, file, userId, false);
                        }
                        else
                        {
                            await HandleFileUploadUnEncrypt(existingDocument, file, isRelated: false, userId);
                        }
                    }
                }
                // 5. Xử lý file liên quan mới
                if (document.RelatedFiles != null)
                {
                    foreach (var file in document.RelatedFiles)
                    {
                        var matchedFile = allFilesInDb.FirstOrDefault(f => f.EncryptedFileName == file.FileName && f.IsRelatedDoc);
                        if (matchedFile != null)
                        {
                            await fileService.AddNewFileVersionAsync(matchedFile.Id, file, userId, false);
                        }
                        else
                        {
                            await HandleFileUploadUnEncrypt(existingDocument, file, isRelated: false, userId);
                        }
                    }
                }
                await unitOfWork.SaveChangesAsync();

                await notificationService.CreateNotificationAsync(
                    userId,
                    NotificationType.DocumentUpdate,
                    $"Công văn đã được cập nhật: {document.Summary}",
                    userId,
                    existingDocument.Id,
                    "Document"
                );
                logger.LogInformation("Successfully updated document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Failure($"Lỗi khi cập nhật công văn: {ex.Message}");
            }
        }


        public async Task<Result<List<DocumentGoViewModel>>> GetAllDocumentCreated(int created, int pageIndex, int pageSize)
        {
            logger.LogInformation("Getting all documents created by user {CreatedBy}, page {PageIndex}, size {PageSize}", created, pageIndex, pageSize);
            try
            {
                var documents = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.Organization)
                    .Include(d => d.Category)
                    .Include(d => d.Department)
                    .Include(d => d.DocumentProcesses)
                    .Include(d => d.FileUploads)
                    .Include(d => d.User)
                    .Where(d => d.CreatedBy == created && !d.IsDeleted)
                    .ToListAsync();

                var pageEntities = await PaginatedList<Document>.CreateAsync(
                   documents.AsQueryable(),
                   pageIndex,
                   pageSize
               );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<DocumentGoViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }
                var pageViewModels = new PaginatedList<DocumentGoViewModel>(
                    mapper.Map<List<DocumentGoViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );
               
                logger.LogInformation("Successfully retrieved {Count} documents created by user {CreatedBy}", pageViewModels.Count, created);
                return Result<List<DocumentGoViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents created by user {CreatedBy}", created);
                return Result<List<DocumentGoViewModel>>.Failure($"Lỗi khi lấy danh sách văn bản đã xử lý: {ex.Message}");
            }
        }
        

        public async Task<Result<PaginatedList<DocumentGoViewModel>>> SearchDocuments(DocumentGoFilterModel filter, int created)
        {
            logger.LogInformation("Searching documents for user {CreatedBy} with filter: Summary={Summary}, Category={Category}", created, filter.Summary, filter.Category);
            try
            {
                var query = unitOfWork.DocumentRepository
                                .GetQuery(d => d.CreatedBy == created);

                if (!string.IsNullOrWhiteSpace(filter.Summary))
                    query = query.Where(x => x.Summary.Contains(filter.Summary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.CategoryId == filter.Category);

                // Project to ViewModel BEFORE paging
                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<DocumentGoViewModel>(mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentGoViewModel>.CreateAsync(projectedQuery, filter.PageIndex, filter.PageSize);

                logger.LogInformation("Successfully searched documents for user {CreatedBy}, found {Count} results", created, paginatedResult.Count);
                return Result<PaginatedList<DocumentGoViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error searching documents for user {CreatedBy}", created);
                return Result<PaginatedList<DocumentGoViewModel>>.Failure($"Lỗi khi tìm kiếm công văn: {ex.Message}");
            }
            
        }

      
    }
}

