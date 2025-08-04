using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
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
       IFileService fileService) : IDocumentArriveService
    {
        public async Task<Result<bool>> StoreDocumentArrive(DocumentArriveAddModel model, int userId)
        {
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
                    ModifiedDate = DateTime.Now

                };

                unitOfWork.DocumentRepository.Add(document);
                await unitOfWork.SaveChangesAsync();

                // 3. Xử lý file chính (IsRelatedDoc = false)
                foreach (var file in model.Files)
                {
                    await HandleFileUpload(document, file, isRelated: false);
                }

                // 4. Xử lý file đính kèm (IsRelatedDoc = true)
                if (model.RelatedFiles != null)
                {
                    foreach (var file in model.RelatedFiles)
                    {
                        await HandleFileUpload(document, file, isRelated: true);
                    }
                }

                // 5. Lưu DB
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }
        public async Task HandleFileUpload(Document document, IFormFile file, bool isRelated)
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
                ModifiedDate = DateTime.Now
            };

            unitOfWork.FileUploadRepository.Add(fileUpload);
        }

        public async Task<Result<DocumentArriveViewModel>> GetDocumentById(int documentId)
        {
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.Id == documentId);
                if (document == null)
                {
                    return Result<DocumentArriveViewModel>.Failure("Không tìm thấy công văn");
                }
                var viewModel =  mapper.Map<DocumentArriveViewModel>(document);
                return Result<DocumentArriveViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentArriveViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<List<DocumentArriveViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize)
        {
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
                return Result<List<DocumentArriveViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentArriveViewModel>>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<PaginatedList<DocumentArriveViewModel>>> SearchDocuments(DocumentArriveFilterModel filter, int created)
        {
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

                return Result<PaginatedList<DocumentArriveViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                return Result<PaginatedList<DocumentArriveViewModel>>.Failure($"Lỗi khi tìm kiếm công văn: {ex.Message}");
            }
        }
    }
}
