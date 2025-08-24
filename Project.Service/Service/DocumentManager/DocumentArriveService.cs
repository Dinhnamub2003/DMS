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
        public async Task<Result<bool>> StoreDocumentArrive(DocumentArriveAddModel model, int userId)
        {
            logger.LogInformation("Starting to store document arrive for user {UserId}", userId);
            try
            {
                // 1. Validate input
                var validationResult = await documentModelValidator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return Result<bool>.Failure(errors);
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
                    Status = DocumentStatus.Create

                };

                unitOfWork.DocumentRepository.Add(document);
                await unitOfWork.SaveChangesAsync();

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
               
                    // 5. Lưu DB
                    await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    userId,
                    NotificationType.DocumentCreate,
                    $"Công văn đến mới được tạo: {model.Summary}",
                    userId,
                    document.Id);
                logger.LogInformation("Successfully stored document arrive {DocumentId} for user {UserId}", document.Id, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error storing document arrive for user {UserId}", userId);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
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

        public async Task<Result<DocumentArriveViewModel>> GetDocumentById(int documentId, int userId)
        {
            logger.LogInformation("Getting document arrive by ID {DocumentId}", documentId);
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.FileUploads)
                    .FirstOrDefaultAsync(d => d.Id == documentId);

                if (document == null)
                {
                    return Result<DocumentArriveViewModel>.Failure("Không tìm thấy công văn");
                }

                // Lấy thông tin user
                var user = await unitOfWork.AppUserRepository.GetQuery()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return Result<DocumentArriveViewModel>.Failure("Không tìm thấy người dùng");
                }

                // Kiểm tra quyền xem nếu công văn mật
                bool isConfidential = document.Security != SecurityLevel.Normal;


                var fileUploadViewModels = new List<FileUploadViewModel>();

                foreach (var file in document.FileUploads)
                {
                    // Nếu là công văn mật và không phải quản lý => ẩn file
                    if (isConfidential)
                    {
                        return Result<DocumentArriveViewModel>.Failure("Tài liệu mật không có quyền xem");
                    }

                    try
                    {
                        string fileName = null;
                        byte[] decryptedContent = null;
                        string contentType = null;

                        if (file.IsEncryptedFile)
                        {
                            (decryptedContent, contentType, fileName) =
                                await fileService.DownloadDecryptedFileAsync(file, (EncryptionService)encryptService);
                        }
                        else
                        {
                            fileName = file.EncryptedFileName;
                        }

                        var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);

                        fileUploadViewModels.Add(new FileUploadViewModel
                        {
                            FileName = fileName,
                            FileSize = file.FileSize,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                            ViewUrl = fileUrlView.Data?.ToString()
                        });
                    }
                    catch (Exception ex)
                    {
                        return Result<DocumentArriveViewModel>.Failure($"Error when view file upload: {ex.Message}");
                    }
                }

                var viewModel = mapper.Map<DocumentArriveViewModel>(document);
                viewModel.FileUploads = fileUploadViewModels;

                logger.LogInformation("Successfully retrieved document arrive {DocumentId}", documentId);
                return Result<DocumentArriveViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document arrive {DocumentId}", documentId);
                return Result<DocumentArriveViewModel>.Failure($"Lỗi: {ex.Message}");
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

                    var viewModel = new DocumentArriveListViewModel
                    {
                        DocumentStatus = dtb?.Status,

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
                        
                        // STT từ TrackingBookNumbers.Number
                        STT = dtb.DocumentTrackingBooks
                            .SelectMany(d => d.TrackingBook?.TrackingBookNumbers ?? new List<TrackingBookNumber>())
                            .Select(tbn => tbn.Number)
                            .FirstOrDefault()
                    };

                    viewModels.Add(viewModel);
                }

                // Create paginated result
                var paginatedResult = new PaginatedList<DocumentArriveListViewModel>(
                    viewModels,
                    totalCount,
                    filter.PageIndex,
                    filter.PageSize
                );

                logger.LogInformation("Successfully searched documents for user {CreatedBy}, found {Count} results", filter.CreatedBy, paginatedResult.Count);
                return Result<List<DocumentArriveListViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents created by user {CreatedBy}", filter.CreatedBy);
                return Result<List<DocumentArriveListViewModel>>.Failure($"Lỗi khi lấy danh sách văn bản đã xử lý: {ex.Message}");
            }
        }

    }
}
