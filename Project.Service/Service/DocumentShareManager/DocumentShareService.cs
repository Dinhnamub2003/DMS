using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Service.Service.Permissons;
using Project.Service.Service.WorkflowManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentShareManager
{
    public class DocumentShareService(IUnitOfWork unitOfWork,
       IMapper mapper, IFileService fileUploadService,
       IPermissionService permissionService,
       IEncryptService encryptService,
       ILogger<DocumentShareService> logger,
       INotificationService notificationService,
       IFileService fileService,
       IDocumentStatusManager documentStatusManager) : IDocumentShareService

    {

        public async Task<Result<bool>> SubmitDocument(DocumentShareAddModel model, int created)
        {
            logger.LogInformation("Starting to submit document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
            try
            {
                var sharedList = model.Model.Select(result => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = created,
                    UserId = result.UserId,
                    IsViewable = result.IsViewable,
                    IsEditable = result.IsEditable,
                    IsDeletable = result.IsDeletable,
                    Request = model.Request,
                    Purpose = SharePurpose.Submit,
                    CreatedDate = DateTime.Now,
                    Status = DocumentShareStatus.Pending,
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();
                // Update status of document
                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                // Create notification
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentSubmit,
                    $"Công văn {model.DocumentId} đã được chia sẻ với bạn.",
                    created,
                    model.DocumentId,
                    "Document"
                );
                logger.LogInformation("Successfully submitted document {DocumentId} to {UserCount} users by user {CreatedBy}", model.DocumentId, sharedList.Count, created);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error submitting document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
                return Result<bool>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }

        }

        public async Task<Result<bool>> FinishDocument(int documentId)
        {
            logger.LogInformation("Starting to finish document {DocumentId}", documentId);
            try
            {
                var document = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == documentId);
                if (document == null)
                {
                    return Result<bool>.Failure($"Không tìm thấy công văn:  {documentId} ");

                }

                document.Status = DocumentShareStatus.Pending;
                document.ModifiedDate = DateTime.Now;

                unitOfWork.DocumentShareRepository.Update(document);
                unitOfWork.SaveChanges();


                logger.LogInformation("Successfully finished document {DocumentId}", documentId);
                return Result<bool>.Success(true);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error finishing document {DocumentId}", documentId);
                return Result<bool>.Failure($"Lỗi khi xử lý công văn: {ex.Message}");
            }

        }


        public async Task<Result<bool>> RecallDocumentShared(int documentId)
        {
            logger.LogInformation("Starting to recall document shared {DocumentId}", documentId);
            try
            {

                // Lấy danh sách chia sẻ chưa xử lý
                var sharedDocuments = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(d => d.DocumentId == documentId && d.Status == DocumentShareStatus.Pending)
                    .ToListAsync();

                if (!sharedDocuments.Any())
                {
                    return Result<bool>.Failure($"Không tìm thấy công văn: {documentId}");
                }

                unitOfWork.DocumentShareRepository.DeleteRange(sharedDocuments);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    sharedDocuments.First().UserId,
                    NotificationType.DocumentRecall,
                    $"Công văn {documentId} đã được thu hồi.",
                    sharedDocuments.First().CreatedBy,
                    documentId,
                    "Document"
                );
                await documentStatusManager.UpdateStatusDocument(documentId, DocumentStatus.Processing);
                logger.LogInformation("Successfully recalled {Count} document shares for document {DocumentId}", sharedDocuments.Count, documentId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error recalling document shared {DocumentId}", documentId);
                return Result<bool>.Failure($"Lỗi khi thu hồi công văn: {ex.Message}");
            }
        }


      
      


        public async Task<Result<bool>> SendRequestFeedBack(DocumentShareAddModel model, int created)
        {
            try
            {


                var sharedList = model.Model.Select(resusult => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = created,
                    UserId = resusult.UserId,
                    IsViewable = resusult.IsViewable,
                    IsEditable = resusult.IsEditable,
                    IsDeletable = resusult.IsDeletable,
                    Request = model.Request,
                    Purpose = SharePurpose.Submit,
                    CreatedDate = DateTime.Now,
                    Status = DocumentShareStatus.Pending
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentSendFeedback,
                    $"Yêu cầu phản hồi công văn {model.DocumentId} đã được gửi.",
                    created,
                    model.DocumentId,
                    "Document"
                );
                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi gửi yêu cầu phản hồi: {ex.Message}");
            }
        }




        public async Task<Result<bool>> PublishDocument(DocumentShareAddModel model, int created)
        {
            try
            {
                var sharedList = model.Model.Select(resusult => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = created,
                    UserId = resusult.UserId,
                    IsViewable = resusult.IsViewable,
                    IsEditable = resusult.IsEditable,
                    IsDeletable = resusult.IsDeletable,
                    Request = model.Request,
                    Purpose = SharePurpose.Submit,
                    CreatedDate = DateTime.Now,
                    Status = DocumentShareStatus.Pending
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentPublish,
                    $"Công văn {model.DocumentId} đã được ban hành.",
                    created,
                    model.DocumentId,
                    "Document"
                );
                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi ban hành công văn: {ex.Message}");
            }

        }

        public async Task<Result<bool>> ForwardDocument(DocumentShareAddModel model, int created)
        {
            try
            {
                var sharedList = model.Model.Select(resusult => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = created,
                    UserId = resusult.UserId,
                    IsViewable = resusult.IsViewable,
                    IsEditable = resusult.IsEditable,
                    IsDeletable = resusult.IsDeletable,
                    Request = model.Request,
                    Purpose = SharePurpose.Submit,
                    CreatedDate = DateTime.Now,
                    Status = DocumentShareStatus.Pending
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentForward,
                    $"Công văn {model.DocumentId} đã được chuyển tiếp.",
                    created,
                    model.DocumentId,
                    "Document"
                );
                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                return Result<bool>.Success(true);

            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi chuyển tiếp công văn: {ex.Message}");
            }
        }

        public async Task<Result<bool>> SendBackDocument(DocumentShareAddModel model, int created)
        {
            try
            {
                var sharedList = model.Model.Select(resusult => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = created,
                    UserId = resusult.UserId,
                    IsViewable = resusult.IsViewable,
                    IsEditable = resusult.IsEditable,
                    IsDeletable = resusult.IsDeletable,
                    Request = model.Request,
                    Purpose = SharePurpose.Submit,
                    CreatedDate = DateTime.Now,
                    Status = DocumentShareStatus.Pending
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    created,
                    NotificationType.DocumentSendBack,
                    $"Công văn {model.DocumentId} đã được gửi lại.",
                    created,
                    model.DocumentId,
                    "Document"
                );
                await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi gửi lại công văn: {ex.Message}");
            }

        }

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetListDocumentCreatedByStatusAsync( DocumentShareFilterModel filter)
        {
            try
            {
                var query = unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.User)
                    .Where(ds => !ds.IsDeleted);

                var filterSummary = filter.Summary?.Trim();
                if (filter.Status != 0)
                {
                    query = query.Where(ds => ds.Status == filter.Status);
                }
                if (!string.IsNullOrWhiteSpace(filterSummary))
                    query = query.Where(x => x.Document.Summary.Contains(filterSummary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.Document.CategoryId == filter.Category);

                if (filter.DocumentType != 0)
                    query = query.Where(x => x.Document.Type == filter.DocumentType);

                if (filter.CreatedBy != 0)
                    query = query.Where(x => x.CreatedBy == filter.CreatedBy);

                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<DocumentShareViewModel>(mapper.ConfigurationProvider);

                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, filter.PageIndex, filter.PageSize);

                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi: {ex.Message}");
            }
        }


        // detail share with me
        public async Task<Result<DocumentSharedAccessModel>> GetDocumentSharedAccessAsync(int userId, int documentSharedId)
        {
            try
            {
                var shared = await unitOfWork.DocumentShareRepository.GetQuery()
                    .FirstOrDefaultAsync(ds => ds.DocumentId == documentSharedId && !ds.IsDeleted && ds.UserId == userId);

                if (shared == null)
                {
                    return Result<DocumentSharedAccessModel>.Failure("Không tìm thấy thông tin chia sẻ cho người dùng.");
                }

                var accessDto = new DocumentSharedAccessModel
                {
                    CanView = shared.IsViewable,
                    CanEdit = shared.IsEditable,
                    CanDelete = shared.IsDeletable
                };


                if (accessDto.CanView)
                {
                    var viewPerm = await permissionService.HasPermissionAsync(userId, "VIEW_DOCUMENT");
                    accessDto.CanView = viewPerm.IsSuccess && viewPerm.Data;
                }

                if (accessDto.CanEdit)
                {
                    var editPerm = await permissionService.HasPermissionAsync(userId, "EDIT_DOCUMENT");
                    accessDto.CanEdit = editPerm.IsSuccess && editPerm.Data;
                }

                if (accessDto.CanDelete)
                {
                    var delPerm = await permissionService.HasPermissionAsync(userId, "DELETE_DOCUMENT");
                    accessDto.CanDelete = delPerm.IsSuccess && delPerm.Data;
                }

                return Result<DocumentSharedAccessModel>.Success(accessDto);
            }
            catch (Exception ex)
            {
                return Result<DocumentSharedAccessModel>.Failure($"Lỗi: {ex.Message}");
            }
        }

        // list-shared-with-me
        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(DocumentShareFilterModel filter, int userId)
        {
            logger.LogInformation("Getting shared documents for user {UserId}, page {PageIndex}, size {PageSize}", userId, filter.PageIndex, filter.PageSize);
            try
            {
                var query = unitOfWork.DocumentShareRepository.GetQuery()
                      .Include(ds => ds.Document)
                      .ThenInclude(d => d.FileUploads)
                      .Include(ds => ds.User)
                      .Where(ds => !ds.IsDeleted && ds.UserId == userId);

                var filterSummary = filter.Summary?.Trim();
                if (filter.Status != 0)
                {
                    query = query.Where(ds => ds.Status == filter.Status);
                }
                if (!string.IsNullOrWhiteSpace(filterSummary))
                    query = query.Where(x => x.Document.Summary.Contains(filterSummary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.Document.CategoryId == filter.Category);

                if (filter.DocumentType != 0)
                    query = query.Where(x => x.Document.Type == filter.DocumentType);

                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<DocumentShareViewModel>(mapper.ConfigurationProvider);
                
                
                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, filter.PageIndex, filter.PageSize);
                
                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting shared documents for user {UserId}", userId);
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi: {ex.Message}");
            }
        }

        // Detail document share by me
        public async Task<Result<DocumentShareViewModel>> GetDetailSharedDocumentByMe(int createdBy, int documentId)
        {
            try
            {
                // Lấy danh sách chia sẻ do người dùng tạo
                var sharedList = await unitOfWork.DocumentShareRepository
                    .GetQuery()
                    .Include(d => d.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Where(ds => ds.CreatedBy == createdBy && ds.Document.Id == documentId)
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào");

                var firstShared = sharedList.First();

                // Lấy danh sách UserId được chia sẻ đến
                var sharedToUserIds = sharedList.Select(x => x.UserId).Distinct().ToList();

                // Truy vấn tên người dùng
                var userNames = await unitOfWork.AppUserRepository
                    .GetQuery()
                    .Where(u => sharedToUserIds.Contains(u.Id))
                    .Select(u => u.FullName)
                    .ToListAsync();

                // Map các file uploads
                var fileUploadViewModels = new List<FileUploadViewModel>();

                foreach (var file in firstShared.Document.FileUploads)
                {
                    try
                    {
                        // Map cơ bản từ entity sang view model
                        var fileVm = mapper.Map<FileUploadViewModel>(file);

                        // Kiểm tra mã hóa
                        if (file.IsEncryptedFile)
                        {
                            (_, _, fileVm.FileName) = await fileUploadService
                                .DownloadDecryptedFileAsync(file, (EncryptionService)encryptService);
                        }
                        else
                        {
                            fileVm.FileName = file.EncryptedFileName;
                        }

                        // Thêm ViewUrl
                        var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                        fileVm.ViewUrl = fileUrlView.Data?.ToString();

                        fileUploadViewModels.Add(fileVm);
                    }
                    catch (Exception ex)
                    {
                        return Result<DocumentShareViewModel>.Failure($"Error when view file upload: {ex.Message}");
                    }
                }

                // Map document share
                var viewModel = mapper.Map<DocumentShareViewModel>(firstShared);
                viewModel.DocumentDetail.FileUploads = fileUploadViewModels;
                viewModel.SharedToUserNames = userNames;

                return Result<DocumentShareViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentShareViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }
        // list shared by me
        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetSharedDocumentsByMe(DocumentShareFilterModel filter,int createdBy)
        {
            try
            {
                var query = unitOfWork.DocumentShareRepository.GetQuery()
                     .Include(ds => ds.Document)
                     .ThenInclude(d => d.FileUploads)
                     .Include(ds => ds.User)
                     .Where(ds => !ds.IsDeleted && ds.CreatedBy == createdBy);

                var filterSummary = filter.Summary?.Trim();
                if (filter.Status != 0)
                {
                    query = query.Where(ds => ds.Status == filter.Status);
                }
               
                if (!string.IsNullOrWhiteSpace(filterSummary))
                    query = query.Where(x => x.Document.Summary.Contains(filterSummary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.Document.CategoryId == filter.Category);

                if (filter.DocumentType != 0)
                    query = query.Where(x => x.Document.Type == filter.DocumentType);

                var projectedQuery = query
                     .OrderByDescending(x => x.CreatedDate)
                     .ProjectTo<DocumentShareViewModel>(mapper.ConfigurationProvider);



             





                var paginatedResult = await PaginatedList<DocumentShareViewModel>.CreateAsync(projectedQuery, filter.PageIndex, filter.PageSize);


                



                return Result<PaginatedList<DocumentShareViewModel>>.Success(paginatedResult);
            }
            catch (Exception ex)
            {
                return Result<PaginatedList<DocumentShareViewModel>>.Failure($"Lỗi khi lấy danh sách: {ex.Message}");
            }
        }
        public async Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId, int userId)
        {
            logger.LogInformation("Getting shared document {DocumentId} for user {UserId}", documentId, userId);
            try
            {
                // Lấy danh sách chia sẻ do người dùng tạo
                var sharedList = await unitOfWork.DocumentShareRepository
                    .GetQuery()
                    .Include(d => d.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Where(ds => ds.User.Id == userId && ds.Document.Id == documentId)
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào");

                var firstShared = sharedList.First();

                // Lấy danh sách UserId được chia sẻ đến
                var sharedToUserIds = sharedList.Select(x => x.UserId).Distinct().ToList();

                // Truy vấn tên người dùng
                var userNames = await unitOfWork.AppUserRepository
                    .GetQuery()
                    .Where(u => sharedToUserIds.Contains(u.Id))
                    .Select(u => u.FullName)
                    .ToListAsync();

                var createdBy = await unitOfWork.DocumentShareRepository.GetQuery().Include(ds => ds.User).Select(x => x.CreatedBy).FirstOrDefaultAsync();

                var sharedByUserName = await unitOfWork.AppUserRepository
                   .GetQuery()
                   .Where(u => (int)createdBy == u.Id)
                   .Select(u => u.FullName)
                   .FirstOrDefaultAsync();
                // Map các file uploads
                var fileUploadViewModels = new List<FileUploadViewModel>();

                foreach (var file in firstShared.Document.FileUploads)
                {
                    try
                    {
                        // Map cơ bản từ entity sang view model
                        var fileVm = mapper.Map<FileUploadViewModel>(file);

                        // Kiểm tra mã hóa
                        if (file.IsEncryptedFile)
                        {
                            (_, _, fileVm.FileName) = await fileUploadService
                                .DownloadDecryptedFileAsync(file, (EncryptionService)encryptService);
                        }
                        else
                        {
                            fileVm.FileName = file.EncryptedFileName;
                        }

                        // Thêm ViewUrl
                        var fileUrlView = await fileService.GenerateFilePreviewUrlAsync(file.Id);
                        fileVm.ViewUrl = fileUrlView.Data?.ToString();

                        fileUploadViewModels.Add(fileVm);
                    }
                    catch (Exception ex)
                    {
                        return Result<DocumentShareViewModel>.Failure($"Error when view file upload: {ex.Message}");
                    }
                }
       

                // Map document share
                var viewModel = mapper.Map<DocumentShareViewModel>(firstShared);
                viewModel.DocumentDetail.FileUploads = fileUploadViewModels;
                viewModel.SharedToUserNames = userNames;
                viewModel.SharedByUserName = sharedByUserName;

                return Result<DocumentShareViewModel>.Success(viewModel);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting shared document {DocumentId} for user {UserId}", documentId, userId);
                return Result<DocumentShareViewModel>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }
    }
}
