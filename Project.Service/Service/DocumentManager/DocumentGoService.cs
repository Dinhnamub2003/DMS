using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentManager
{
    public class DocumentGoService(
       IUnitOfWork unitOfWork,
       IMapper mapper,
       IEncryptService encryptService,
       IFileService fileService,
       DocumentModelValidator documentModelValidator) : IDocumentGoService
    {
        public async Task<Result<Document>> AddDocumentAsync(DocumentGoAddModel model, int userId)
        {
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
               
                 var   document = new Document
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
                    };

                    unitOfWork.DocumentRepository.Add(document);
                     await unitOfWork.SaveChangesAsync();

                // 3. Upload files
                if (model.Files != null)
                {
                    foreach (var file in model.Files)
                    {
                        await HandleFileUpload(document, file, isRelated: false,userId);
                    }
                }

                if (model.RelatedFiles != null)
                {
                    foreach (var file in model.RelatedFiles)
                    {
                        await HandleFileUpload(document, file, isRelated: true,userId);
                    }
                }

                await unitOfWork.SaveChangesAsync();


                return Result<Document>.Success(document);
            }
            catch (Exception ex)
            {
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

        public async Task<Result<bool>> DeleteDocument(int documentId)
        {
            try
            {
                // 1. Lấy document
                var document = await unitOfWork.DocumentRepository
                    .GetQuery()
                    .Include(d => d.FileUploads)
                    .FirstOrDefaultAsync(d => d.Id == documentId && !d.IsDeleted);

                if (document == null)
                    return Result<bool>.Failure("Không tìm thấy công văn.");

                // 2. Lấy danh sách file path từ các file đính kèm
                var blobNames = document.FileUploads?
                    .Where(f => !f.IsDeleted && !string.IsNullOrEmpty(f.Path))
                    .Select(f => f.Path)
                    .ToList() ?? new List<string>();

                // 3. Xóa file khỏi Azure Blob Storage
                var deleteResult = await fileService.DeleteMultipleFilesFromBlobAsync(blobNames);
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

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Xóa công văn thất bại: {ex.Message}");
            }
        }



        public async Task<Result<List<DocumentGoViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize)
        {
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
                return Result<List<DocumentGoViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentGoViewModel>>.Failure($"Lỗi khi lấy danh sách: {ex.Message}");
            }
        }

        public async Task<Result<DocumentGoViewModel>> GetDocumentById(int documentId)
        {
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
                        // Sử dụng FileService để download và giải mã file từ Azure Blob
                        var (decryptedContent, contentType, fileName) = await fileService.DownloadDecryptedFileAsync(file, (EncryptionService)encryptService);
                        
                        // Chuyển nội dung đã giải mã thành base64
                        var base64Content = Convert.ToBase64String(decryptedContent);

                        fileUploadViewModels.Add(new FileUploadViewModel
                        {
                            FileName = fileName,
                            Base64Content = base64Content,
                            CreatedDate = file.CreatedDate,
                            FileSize = file.FileSize,
                            ModifiedDate = file.ModifiedDate,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                        });
                    }
                    catch (Exception ex)
                    {
                        // Log error và bỏ qua file lỗi, hoặc có thể thêm file với thông báo lỗi
                        Console.WriteLine($"Lỗi khi xử lý file {file.Id}: {ex.Message}");
                        
                        // Thêm file với thông tin cơ bản và thông báo lỗi
                        fileUploadViewModels.Add(new FileUploadViewModel
                        {
                            FileName = "Lỗi giải mã file",
                            Base64Content = "",
                            CreatedDate = file.CreatedDate,
                            FileSize = file.FileSize,
                            ModifiedDate = file.ModifiedDate,
                            IsRelated = file.IsRelatedDoc,
                            Version = file.Version,
                        });
                    }
                }

                var documentViewModel = mapper.Map<DocumentGoViewModel>(document);
                documentViewModel.FileUploads = fileUploadViewModels;

                return Result<DocumentGoViewModel>.Success(documentViewModel);

            }
            catch (Exception ex)
            {
                return Result<DocumentGoViewModel>.Failure($"Lỗi: {ex.Message}");

            }
        }


        public async Task<Result<bool>> UpdateDocumentAsync(DocumentGoUpdateModel document, int userId)
        {
            try
            {
                // 1. Validate
                var validationResult = await documentModelValidator.ValidateAsync(document);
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
                // 4. Xử lý file đính kèm mới
                if (document.Files != null)
                {
                    foreach (var file in document.Files)
                    {
                        if (int.TryParse(file.Name, out int existingFileId)) // file.Name là ID file cũ -> cập nhật phiên bản
                        {
                            await fileService.AddNewFileVersionAsync(existingFileId, file);
                        }
                        else
                        {
                            await HandleFileUpload(existingDocument, file, isRelated: false, userId);
                        }
                    }
                }
                // 5. Xử lý file liên quan mới
                if (document.RelatedFiles != null)
                {
                    foreach (var file in document.RelatedFiles)
                    {
                        if (int.TryParse(file.Name, out int existingRelatedFileId))
                        {
                            await fileService.AddNewFileVersionAsync(existingRelatedFileId, file);
                        }
                        else
                        {
                            await HandleFileUpload(existingDocument, file, isRelated: true, userId);
                        }
                    }
                }
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi cập nhật công văn: {ex.Message}");
            }
        }


        public async Task<Result<List<DocumentGoViewModel>>> GetAllDocumentCreated(int created, int pageIndex, int pageSize)
        {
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
                return Result<List<DocumentGoViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentGoViewModel>>.Failure($"Lỗi khi lấy danh sách văn bản đã xử lý: {ex.Message}");
            }
        }
        

        public async Task<Result<PaginatedList<DocumentGoViewModel>>> SearchDocuments(DocumentGoFilterModel filter, int created)
        {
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

                return Result<PaginatedList<DocumentGoViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                return Result<PaginatedList<DocumentGoViewModel>>.Failure($"Lỗi khi tìm kiếm công văn: {ex.Message}");
            }
            
        }

    }
}

