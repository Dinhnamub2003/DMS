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
                    SymbolNumber = model.SymbolNumber,
                    Security = model.Security,
                    Location = LocationType.Arrive,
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
                            CreatedDate = file.CreatedDate,
                            FileSize = file.FileSize,
                            ModifiedDate = file.ModifiedDate,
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


        public async Task<Result<List<DocumentArriveViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize)
        {
            logger.LogInformation("Getting all document arrives for user {UserId}, page {PageIndex}, size {PageSize}", userId, pageIndex, pageSize);
            try
            {
                var documents = unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.CreatedBy == userId && d.Location == LocationType.Arrive)
                    .ToList();
                if (documents == null || !documents.Any())
                {
                    return Result<List<DocumentArriveViewModel>>.Failure("Không tìm thấy công văn");
                }
                
                var pageEntities = await PaginatedList<Document>.CreateAsync(
                   documents.AsQueryable(),
                   pageIndex,
                   pageSize
               );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<DocumentArriveViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }
                var pageViewModels = new PaginatedList<DocumentArriveViewModel>(
                    mapper.Map<List<DocumentArriveViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );
                var viewModels = mapper.Map<List<DocumentArriveViewModel>>(documents);
                logger.LogInformation("Successfully retrieved {Count} document arrives for user {UserId}", viewModels.Count, userId);
                return Result<List<DocumentArriveViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document arrives for user {UserId}", userId);
                return Result<List<DocumentArriveViewModel>>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentArriveViewModel>>> SearchDocuments(DocumentArriveFilterModel filter, int created)
        {
            logger.LogInformation("Searching document arrives for user {CreatedBy} with filter: Summary={Summary}, Category={Category}, Urgency={Urgency}", created, filter.Summary, filter.Category, filter.Urgency);
            try
            {
                var query = unitOfWork.DocumentRepository.GetQuery(d => d.CreatedBy == created);

                var filterSummary = filter.Summary?.Trim();

                if (!string.IsNullOrWhiteSpace(filterSummary))
                    query = query.Where(x => x.Summary.Contains(filterSummary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.CategoryId == filter.Category);

                if (filter.Urgency.HasValue)
                    query = query.Where(x => x.Urgency == filter.Urgency);

                // Project to ViewModel BEFORE paging
                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<DocumentArriveViewModel>(mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentArriveViewModel>.CreateAsync(projectedQuery, filter.PageIndex, filter.PageSize);

                logger.LogInformation("Successfully searched document arrives for user {CreatedBy}, found {Count} results", created, paginatedResult.Count);
                return Result<PaginatedList<DocumentArriveViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error searching document arrives for user {CreatedBy}", created);
                return Result<PaginatedList<DocumentArriveViewModel>>.Failure($"Lỗi khi tìm kiếm công văn: {ex.Message}");
            }
        }
    }
}
