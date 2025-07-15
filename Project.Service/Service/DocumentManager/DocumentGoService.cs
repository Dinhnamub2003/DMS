using AutoMapper;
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
using Project.Model.Model.UserModel;
using Project.Service.Service.DocumentHistoryManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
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
       DocumentModelValidator documentModelValidator,
       IDocumentHistoryService documentHistoryService,
       IDocumentProcessService documentProcessService) : IDocumentGoService
    {
  
        public async Task<Result<bool>> AddDocument(DocumentGoAddModel model, int userId)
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
                    SymbolNumber = "",
                    Security = model.Security,
                    Location = LocationType.Go,
                    Type = DocumentType.NewDocument,
                    ProcessingEndDate = model.ProcessingEndDate,
                    CategoryId = model.CategoryId,
                    DeptId = model.DeptId,
                    OrganizationId = model.OrganizationId,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
              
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
                //// Document History
                //await documentHistoryService.CreateHistoryAsync(
                //    documentId: document.Id,
                //    actionId: 1,
                //    createdByName:"Nam",
                //    toSomebody: null
                //);
                await documentProcessService.SaveDraftDocument(document.Id, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error: {ex.Message}");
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
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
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
                    return Result<bool>.Failure("Not found document.");

                // 2. Lấy danh sách file path từ các file đính kèm
                var blobNames = document.FileUploads?
                    .Where(f => !f.IsDeleted && !string.IsNullOrEmpty(f.Path))
                    .Select(f => f.Path)
                    .ToList() ?? new List<string>();

                // 3. Xóa file khỏi Azure Blob Storage
                var deleteResult = await fileService.DeleteMultipleFilesFromBlobAsync(blobNames);
                if (!deleteResult.IsSuccess)
                    return Result<bool>.Failure($"Delete failed: {deleteResult.Error}");

                // 4. Soft-delete document và các file đính kèm
                document.IsDeleted = true;
                document.DeleteAt = DateTime.UtcNow;

                foreach (var file in document.FileUploads)
                {
                    file.IsDeleted = true;
                    file.DeleteAt = DateTime.UtcNow;
                }

                unitOfWork.DocumentRepository.Update(document);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Delete document failed: {ex.Message}");
            }
        }



        public async Task<Result<List<DocumentGoViewModel>>> GetAllDocumentByUser(int userId)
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
                var documentViewModels = mapper.Map<List<DocumentGoViewModel>>(documents);
                return Result<List<DocumentGoViewModel>>.Success(documentViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentGoViewModel>>.Failure($"Error retrieving Document: {ex.Message}");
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
                    .Include(d =>d.User)
                    .FirstOrDefaultAsync(d => d.Id == documentId);

                if (document == null)
                {
                    return Result<DocumentGoViewModel>.Failure($"Document  with ID {documentId} not found");

                }
            
                var documentViewModel = mapper.Map<DocumentGoViewModel>(document);
                

                return Result<DocumentGoViewModel>.Success(documentViewModel);

            }
            catch (Exception ex)
            {
                return Result<DocumentGoViewModel>.Failure($"Error retrieving document: {ex.Message}");

            }
        }


        public Task<Result<bool>> UpdateDocument(DocumentGoViewModel document)
        {
            throw new NotImplementedException();
        }
    }
}
