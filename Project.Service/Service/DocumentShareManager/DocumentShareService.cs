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

        public async Task<Result<bool>> FinishDocument(int documentId, int userId)
        {
            logger.LogInformation("Starting to finish document {DocumentId} for user {UserId}", documentId, userId);
            try
            {
                // Tìm tất cả DocumentShare có cùng DocumentId và UserId
                var documentShares = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                    .Include(d => d.User)
                    .Where(d => d.DocumentId == documentId && d.UserId == userId && !d.IsDeleted)
                    .ToListAsync();

                if (!documentShares.Any())
                {
                    logger.LogWarning("No document shares found for DocumentId: {DocumentId}, UserId: {UserId}", documentId, userId);
                    return Result<bool>.Failure($"Không tìm thấy công văn chia sẻ cho người dùng");
                }

                // Kiểm tra xem có thể finish không (chỉ finish khi đang ở trạng thái Processing)
                var processingShares = documentShares.Where(d => d.Status == DocumentShareStatus.Processing).ToList();
                if (!processingShares.Any())
                {
                    logger.LogWarning("No document shares in Processing status for DocumentId: {DocumentId}, UserId: {UserId}", documentId, userId);
                    return Result<bool>.Failure($"Không thể hoàn thành công văn khi không ở trạng thái xử lý");
                }

                // Cập nhật trạng thái tất cả DocumentShare đang Processing
                foreach (var share in processingShares)
                {
                    share.Status = DocumentShareStatus.Finished;
                    share.ModifiedDate = DateTime.Now;
                    unitOfWork.DocumentShareRepository.Update(share);
                }

                // Lưu thay đổi
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully finished {Count} document shares for DocumentId: {DocumentId}, UserId: {UserId}", 
                    processingShares.Count, documentId, userId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error finishing document {DocumentId} for user {UserId}", documentId, userId);
                return Result<bool>.Failure($"Lỗi khi hoàn thành công văn: {ex.Message}");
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
                    Purpose = SharePurpose.SendBack,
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

        public async Task<Result<PaginatedList<DocumentShareViewModel>>> GetListDocumentByStatusAsync(int userId, DocumentShareFilterModel filter)
        {
            try
            {
                var query = unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                    .ThenInclude(d => d.FileUploads)
                    .Include(d => d.Document.Category)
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

                if ( filter.CreatedBy != null)
                    query = query.Where(x => x.Document.CreatedBy == filter.CreatedBy);
                else
                {
                    query= query.Where(x => x.UserId == userId);
                }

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




        public async Task<Result<DocumentSharedAccessModel>> GetDocumentSharedAccessAsync(int userId, int documentSharedId)
        {
            try
            {
                var shared = await unitOfWork.DocumentShareRepository.GetQuery()
                    .FirstOrDefaultAsync(ds => ds.DocumentId == documentSharedId && !ds.IsDeleted && (ds.UserId == userId || ds.Document.CreatedBy == userId));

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

        private async Task<List<DocumentHistoryModel>> GenerateCompleteHistoryAsync(int documentId, int userId)
        {
            try
            {
                var completeHistory = new List<DocumentHistoryModel>();

                // 1. Lấy lịch sử từ DocumentShare
                var documentShares = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.User)
                    .Include(ds => ds.Document)
                    .Where(ds => ds.DocumentId == documentId && !ds.IsDeleted)
                    .OrderBy(ds => ds.CreatedDate)
                    .ToListAsync();

                foreach (var share in documentShares)
                {
                    var senderName = await unitOfWork.AppUserRepository.GetQuery()
                        .Where(u => u.Id == share.CreatedBy)
                        .Select(u => u.FullName)
                        .FirstOrDefaultAsync() ?? "Unknown User";

                    var receiverName = share.User?.FullName ?? "Unknown User";

                    var purposeText = share.Purpose switch
                    {
                        SharePurpose.Submit => "trình công văn",
                        SharePurpose.SendBack => "gửi lại",
                        SharePurpose.Publish => "ban hành",
                        _ => "chia sẻ"
                    };

                    completeHistory.Add(new DocumentHistoryModel
                    {
                        Action = $"{senderName} {purposeText} {receiverName}",
                        Status = share.Status,
                        Date = share.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss"),
                        Request = null,
                        UserName = senderName,
                        TargetName = receiverName
                    });
                }

                // 2. Lấy lịch sử từ DocumentProcess
                var documentProcesses = await unitOfWork.DocumentProcessRepository.GetQuery()
                    .Include(dp => dp.DocumentShare)
                    .Where(dp => dp.DocumentShare.DocumentId == documentId && !dp.IsDeleted)
                    .OrderBy(dp => dp.CreatedDate)
                    .ToListAsync();

                foreach (var process in documentProcesses)
                {
                    var processText = process.Status switch
                    {
                        ProcessStatus.Accepted => "đã chấp nhận",
                        ProcessStatus.Rejected => "đã từ chối",
                        ProcessStatus.Signed => "đã ký",
                        ProcessStatus.Publish => "đã ban hành",
                        ProcessStatus.Assign => "đã ủy quyền",
                        _ => "đã xử lý"
                    };

                    // Sử dụng UserName (người gửi) và TargetName (người nhận) từ DocumentProcess
                    var senderName = process.UserName ?? "Unknown User";
                    var receiverName = process.TargetName ?? "Unknown User";

                    var actionText = $"{senderName} {processText}";
                    if (!string.IsNullOrEmpty(process.Request))
                    {
                        actionText += $" - Lý do: {process.Request}";
                    }

                    completeHistory.Add(new DocumentHistoryModel
                    {
                        Action = actionText,
                        Status = DocumentShareStatus.Processing, // Sử dụng trạng thái mặc định cho Process
                        Date = process.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss"),
                        Request = process.Request,
                        UserName = senderName,
                        TargetName = receiverName
                    });
                }

                // 3. Sắp xếp theo thời gian
                return completeHistory.OrderBy(h => h.Date).ToList();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating complete history for document {DocumentId}, user {UserId}", documentId, userId);
                return new List<DocumentHistoryModel>();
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
                      .Include(d => d.Document.Category)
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
                        .Include(d => d.Document.Category)
                    .Where(ds => ds.CreatedBy == createdBy && ds.Document.Id == documentId)
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào");

                var firstShared = sharedList.First();

                // Tự động cập nhật trạng thái từ Pending sang Processing cho người nhận
                var pendingShares = sharedList.Where(ds => ds.Status == DocumentShareStatus.Pending).ToList();
                foreach (var pendingShare in pendingShares)
                {
                    pendingShare.Status = DocumentShareStatus.Processing;
                    pendingShare.ModifiedDate = DateTime.Now;
                    unitOfWork.DocumentShareRepository.Update(pendingShare);
                }

                // Lưu thay đổi trạng thái
                if (pendingShares.Any())
                {
                    await unitOfWork.SaveChangesAsync();
                    logger.LogInformation("Auto-updated {Count} document shares from Pending to Processing for document {DocumentId}", pendingShares.Count, documentId);
                }

                // Lấy lịch sử hoàn chỉnh
                var completeHistory = await GenerateCompleteHistoryAsync(documentId, createdBy);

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
                viewModel.DocumentHistory = completeHistory; // Sử dụng lịch sử hoàn chỉnh
               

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
                     .Include(d => d.Document.Category)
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
                var sharedList = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(d => d.Document.Category)
                    .Where(ds => (ds.User.Id == userId || ds.CreatedBy == userId) && ds.Document.Id == documentId &&(ds.IsViewable == true && ds.IsEditable == true))
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào");

                var firstShared = sharedList.First();

                // Tự động cập nhật trạng thái từ Pending sang Processing cho người nhận
                var pendingShares = sharedList.Where(ds => ds.UserId == userId && ds.Status == DocumentShareStatus.Pending).ToList();
                foreach (var pendingShare in pendingShares)
                {
                    pendingShare.Status = DocumentShareStatus.Processing;
                    pendingShare.ModifiedDate = DateTime.Now;
                    unitOfWork.DocumentShareRepository.Update(pendingShare);
                }

                // Lưu thay đổi trạng thái
                if (pendingShares.Any())
                {
                    await unitOfWork.SaveChangesAsync();
                    logger.LogInformation("Auto-updated {Count} document shares from Pending to Processing for user {UserId}", pendingShares.Count, userId);
                }

                // Lấy lịch sử hoàn chỉnh
                var completeHistory = await GenerateCompleteHistoryAsync(documentId, userId);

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
                viewModel.DocumentHistory = completeHistory; // Sử dụng lịch sử hoàn chỉnh
               

                return Result<DocumentShareViewModel>.Success(viewModel);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting shared document {DocumentId} for user {UserId}", documentId, userId);
                return Result<DocumentShareViewModel>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }

 
        public async Task<Result<bool>> UpdateDocumentShareStatus(int userId, int documentId, DocumentShareStatus status)
        {
            logger.LogInformation("Starting to update document share status. UserId: {UserId}, DocumentId: {DocumentId}, NewStatus: {Status}", userId, documentId, status);
            
            try
            {
                // Kiểm tra xem có document share nào được tạo bởi user này và có documentId này không
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                    .FirstOrDefaultAsync(ds => ds.UserId == userId && ds.DocumentId == documentId);

                if (documentShare == null)
                {
                    logger.LogWarning("Document share not found for UserId: {UserId}, DocumentId: {DocumentId}", userId, documentId);
                    return Result<bool>.Failure("Không tìm thấy document share để cập nhật");
                }

                // Kiểm tra xem trạng thái hiện tại có phải là Pending không
                if (documentShare.Status != DocumentShareStatus.Pending)
                {
                    logger.LogWarning("Document share status is not Pending. Current status: {CurrentStatus}, DocumentId: {DocumentId}", documentShare.Status, documentId);
                    return Result<bool>.Failure("Chỉ có thể cập nhật trạng thái khi document share đang ở trạng thái Pending");
                }

                // Kiểm tra xem trạng thái mới có phải là Processing không
                if (status != DocumentShareStatus.Processing)
                {
                    logger.LogWarning("New status must be Processing. Provided status: {Status}, DocumentId: {DocumentId}", status, documentId);
                    return Result<bool>.Failure("Chỉ có thể chuyển trạng thái về Processing");
                }

                // Cập nhật trạng thái
                documentShare.Status = status;
                documentShare.ModifiedDate = DateTime.Now;

                // Lưu thay đổi
                unitOfWork.DocumentShareRepository.Update(documentShare);
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully updated document share status. UserId: {UserId}, DocumentId: {DocumentId}, NewStatus: {Status}", userId, documentId, status);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document share status. UserId: {UserId}, DocumentId: {DocumentId}, NewStatus: {Status}", userId, documentId, status);
                return Result<bool>.Failure($"Lỗi khi cập nhật trạng thái document share: {ex.Message}");
            }
        }

    }
}
