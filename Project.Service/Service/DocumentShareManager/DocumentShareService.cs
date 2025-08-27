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
       IDocumentStatusManager documentStatusManager,
       IDocumentProcessService documentProcessService) : IDocumentShareService

    {

        public async Task<Result<bool>> SubmitDocumentGo(DocumentShareAddModel model, int created)
        {
            logger.LogInformation("Starting to submit document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
            try
            {
                // Chỉ add 1 document share
                var documentShare = new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    UserId = model.Model.First().UserId, // Lấy user đầu tiên
                    Status = DocumentShareStatus.Pending, // Để trạng thái Pending
                    IsViewable = model.Model.First().IsViewable,
                    IsEditable = model.Model.First().IsEditable,
                    IsDeletable = model.Model.First().IsDeletable,
                    CreatedBy = created,
                    ModifiedDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                unitOfWork.DocumentShareRepository.Add(documentShare);
                await unitOfWork.SaveChangesAsync();

                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.Id == model.DocumentId)
                    .Select(d => new { d.DocumentName, d.Status })
                    .FirstOrDefaultAsync();
                var documentProcessModel = new DocumentProcessAddModel
                {
                    DocumentName = document.DocumentName,
                    UserNameId = model.Model.First().UserId,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id
                };
                await documentProcessService.InsertDocumentProcess(documentProcessModel);

                if(document.Status == DocumentStatus.Create)
                {
                    await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                }
                
                // Create notification
                await notificationService.CreateNotificationAsync(
                    model.Model.First().UserId,
                    NotificationType.DocumentSubmit,
                    $"Công văn {documentProcessModel.DocumentName} đã được chia sẻ với bạn.",
                    created,
                    model.DocumentId,
                    "Document"
                );

                logger.LogInformation("Successfully submitted document {DocumentId} and created document process by user {CreatedBy}", model.DocumentId, created);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error submitting document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
                return Result<bool>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }
        public async Task<Result<bool>> SubmitDocumentArrive(DocumentShareAddModel model, int created)
        {
            logger.LogInformation("Starting to submit document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
            try
            {
                // Chỉ add 1 document share
                var documentShare = new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    UserId = model.Model.First().UserId, // Lấy user đầu tiên
                    Status = DocumentShareStatus.Pending, // Để trạng thái Pending
                    IsViewable = model.Model.First().IsViewable,
                    IsEditable = model.Model.First().IsEditable,
                    IsDeletable = model.Model.First().IsDeletable,
                    CreatedBy = created,
                    ModifiedDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                unitOfWork.DocumentShareRepository.Add(documentShare);
                await unitOfWork.SaveChangesAsync();

                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.Id == model.DocumentId)
                    .Select(d => new { d.DocumentName, d.Status })
                    .FirstOrDefaultAsync();
                var documentProcessModel = new DocumentProcessAddModel
                {
                    DocumentName = document.DocumentName,
                    UserNameId = model.Model.First().UserId,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id
                };
                await documentProcessService.InsertDocumentProcess(documentProcessModel);

                if (document.Status == DocumentStatus.SaveTrackingBook)
                {
                    await documentStatusManager.UpdateStatusDocument((int)model.DocumentId, DocumentStatus.Processing);
                }

                // Create notification
                await notificationService.CreateNotificationAsync(
                    model.Model.First().UserId,
                    NotificationType.DocumentSubmit,
                    $"Công văn {documentProcessModel.DocumentName} đã được chia sẻ với bạn.",
                    created,
                    model.DocumentId,
                    "Document"
                );

                logger.LogInformation("Successfully submitted document {DocumentId} and created document process by user {CreatedBy}", model.DocumentId, created);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error submitting document {DocumentId} by user {CreatedBy}", model.DocumentId, created);
                return Result<bool>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }
        public async Task<Result<bool>> FinishDocument(int documentShareId)
        {
            logger.LogInformation("Starting to finish document share {DocumentShareId}", documentShareId);
            try
            {
                // Tìm DocumentShare theo Id
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(d => d.Id == documentShareId)
                    .FirstOrDefaultAsync();

                if (documentShare == null)
                {
                    logger.LogWarning("Document share not found for Id: {DocumentShareId}", documentShareId);
                    return Result<bool>.Failure($"Không tìm thấy công văn chia sẻ");
                }

                // Kiểm tra xem có thể finish không (chỉ finish khi đang ở trạng thái Processing)
                if (documentShare.Status != DocumentShareStatus.Processing)
                {
                    logger.LogWarning("Document share is not in Processing status. Current status: {CurrentStatus}, Id: {DocumentShareId}", 
                        documentShare.Status, documentShareId);
                    return Result<bool>.Failure($"Không thể hoàn thành công văn khi không ở trạng thái xử lý");
                }

                // Cập nhật trạng thái thành Finished
                documentShare.Status = DocumentShareStatus.Finished;
                documentShare.ModifiedDate = DateTime.Now;
                unitOfWork.DocumentShareRepository.Update(documentShare);

                // Lưu thay đổi
                await unitOfWork.SaveChangesAsync();

                logger.LogInformation("Successfully finished document share {DocumentShareId}", documentShareId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error finishing document share {DocumentShareId}", documentShareId);
                return Result<bool>.Failure($"Lỗi khi hoàn thành công văn: {ex.Message}");
            }
        }
          
        public async Task<Result<bool>> SendBackDocument(DocumentShareAddModel model, int created)
        {
            try
            {
                var documentShare = new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    UserId = model.Model.First().UserId, // Lấy user đầu tiên
                    Status = DocumentShareStatus.Pending, // Để trạng thái Pending
                    IsViewable = model.Model.First().IsViewable,
                    IsEditable = model.Model.First().IsEditable,
                    IsDeletable = model.Model.First().IsDeletable,
                    CreatedBy = created,
                    ModifiedDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                unitOfWork.DocumentShareRepository.Add(documentShare);
                await unitOfWork.SaveChangesAsync();

                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Where(d => d.Id == model.DocumentId)
                    .Select(d => new { d.DocumentName, d.Status })
                    .FirstOrDefaultAsync();
                var documentProcessModel = new DocumentProcessAddModel
                {
                    DocumentName = document.DocumentName,
                    UserNameId = model.Model.First().UserId,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id
                };
                await documentProcessService.InsertDocumentProcess(documentProcessModel);

                await notificationService.CreateNotificationAsync(
                    model.Model.First().UserId,
                    NotificationType.DocumentSendBack,
                    $"Công văn {document.DocumentName} đã được gửi lại.",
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

        public async Task<Result<List<DocumentGoListModel>>> GetListDocumentByStatusAsync(DocumentShareFilterModel filter)
        {
            try
            {
                var latestIdsQuery = unitOfWork.DocumentShareRepository.GetQuery(ds => ds.UserId == filter.UserId)
                    .GroupBy(ds => ds.DocumentId)                              
                    .Select(g => g.OrderByDescending(x => x.Id)
                                  .Select(x => x.Id)
                                  .FirstOrDefault());

                var query = unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(ds => ds.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(ds => ds.Document.Category)
                    .Include(ds => ds.Document.Department)
                    .Include(ds => ds.Document.DocumentTrackingBooks)
                        .ThenInclude(dtb => dtb.TrackingBook)
                    .Include(ds => ds.User)
                    .Where(ds => latestIdsQuery.Contains(ds.Id) && ds.UserId == filter.UserId);

                var filterSummary = filter.Summary?.Trim();
                if (filter.Status != null && filter.Status != DocumentShareStatus.All)
                    query = query.Where(ds => ds.Status == filter.Status);

                if (!string.IsNullOrWhiteSpace(filterSummary))
                    query = query.Where(x => x.Document.Summary.Contains(filterSummary));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ModifiedDate <= filter.ToDate.Value);

                if (filter.Category.HasValue)
                    query = query.Where(x => x.Document.CategoryId == filter.Category);

                if (filter.DocumentType != null && filter.DocumentType != DocumentType.All)
                    query = query.Where(x => x.Document.Type == filter.DocumentType);

                var totalCount = await query.CountAsync();

                // Apply pagination
                var documentList = await query
                    .OrderByDescending(dtb => dtb.CreatedDate)
                    .Skip((filter.PageIndex - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync();

                // Convert to ViewModel
                var viewModels = new List<DocumentGoListModel>();
                int sequenceNumber = (filter.PageIndex - 1) * filter.PageSize + 1;
                
                foreach (var dtb in documentList)
                {
                    // Get file paths
                    var filePaths = "";
                    if (dtb.Document?.FileUploads != null && dtb.Document.FileUploads.Any())
                    {
                        try
                        {
                            var previewUrls = new List<string>();
                            foreach (var file in dtb.Document.FileUploads)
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
                            logger.LogWarning(ex, "Error generating file preview URLs for document {DocumentId}", dtb.Document.Id);
                            // Fallback to direct paths if preview generation fails
                            filePaths = string.Join(", ", dtb.Document.FileUploads.Select(f => f.Path));
                        }
                    }

                    var viewModel = new DocumentGoListModel
                    {
                        // Trích yếu (từ Document)
                        Summary = dtb?.Document.Summary,

                        UrgencyLevel = dtb?.Document.Urgency,

                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = dtb.Document.DocumentTrackingBooks.Select(d => d.ValueReferenceNumber).FirstOrDefault(),

                        // Ngày ban hành (từ DocumentTrackingBook)
                        PublishDate = dtb.Document.DocumentTrackingBooks.Select(d => d.PublishDate).FirstOrDefault(),

                        // Ngày soạn thảo (từ Document)
                        CreatedDate = dtb.CreatedDate,
                        SecurityLevel = dtb?.Document.Security,

                        // Files (từ Document - FileUploads) - sử dụng preview URLs
                        FilePaths = filePaths,
                        DocumentId = dtb.Document.Id,
                        DepartmentId = dtb.Document.DeptId,
                        DepartmentName = dtb.Document.Department?.Name ?? "Không xác định",
                        DocumentStatus = dtb.Document.Status

                    };

                    viewModels.Add(viewModel);
                }
                
                logger.LogInformation("Successfully searched documents for user {UserId}, found {Count} results", filter.UserId, viewModels.Count);
                return Result<List<DocumentGoListModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting documents for user {UserId}", filter.UserId);
                return Result<List<DocumentGoListModel>>.Failure($"Lỗi khi lấy danh sách văn bản: {ex.Message}");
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
                    var viewPerm = await permissionService.HasPermissionAsync(userId, "VIEW_OUTGOING_DOCUMENT");
                    accessDto.CanView = viewPerm.IsSuccess && viewPerm.Data;
                }

                if (accessDto.CanEdit)
                {
                    var editPerm = await permissionService.HasPermissionAsync(userId, "EDIT_OUTGOING_DOCUMENT");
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
                    .OrderByDescending(x => x.DocumentProcess != null ? x.DocumentProcess.Id : 0)
                    .ToListAsync();

                foreach (var item in documentProcesses)
                {
                    // Thêm thông tin từ DocumentShare
                    var shareStatus = item.DocumentShare.Status;

                    string processActionText = null;
                    if (item.DocumentProcess?.Status != null)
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
                    if (item.DocumentProcess?.Request != null)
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
                        UserName = item.DocumentProcess?.UserName,
                        TargetName = item.DocumentProcess?.TargetName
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
                    .Include(d => d.Document.Department)
                    .Include(d => d.Document.Organization)
                    .Where(ds => ds.Document.Id == documentId
                        && ds.IsViewable == true
                        && ds.IsEditable == true
                    )
                    .OrderByDescending(ds => ds.Id)
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào");

                var firstShared = sharedList.First();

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
                logger.LogError(ex, "Error getting shared document {DocumentId} for user {UserId}", documentId);
                return Result<DocumentShareViewModel>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateStatusToProcessing(int userId, int sharedId)
        {
            logger.LogInformation("Starting to update document share status from Pending to Processing. UserId: {UserId}", userId);
            
            try
            {
                // Tìm tất cả document shares có trạng thái Pending cho user và document cụ thể
                var pendingShares = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(ds => ds.Id == sharedId && ds.Status == DocumentShareStatus.Pending)
                    .ToListAsync();

                if (!pendingShares.Any())
                {
                    logger.LogWarning("No pending document shares found for UserId: {UserId}", userId);
                    return Result<bool>.Failure("Không tìm thấy document share nào ở trạng thái Pending để cập nhật");
                }

                // Cập nhật trạng thái từ Pending sang Processing
                foreach (var pendingShare in pendingShares)
                {
                    pendingShare.Status = DocumentShareStatus.Processing;
                    pendingShare.ModifiedDate = DateTime.Now;
                    unitOfWork.DocumentShareRepository.Update(pendingShare);
                }

                // Lưu thay đổi trạng thái
                await unitOfWork.SaveChangesAsync();
                
                logger.LogInformation("Successfully updated {Count} document shares from Pending to Processing for UserId: {UserId}", 
                    pendingShares.Count, userId);
                
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document share status from Pending to Processing. UserId: {UserId}", userId);
                return Result<bool>.Failure($"Lỗi khi cập nhật trạng thái document share: {ex.Message}");
            }
        }

    }
}
