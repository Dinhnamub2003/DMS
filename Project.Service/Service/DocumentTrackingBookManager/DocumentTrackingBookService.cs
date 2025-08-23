using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.StamModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Shared.Common;
using Project.Shared.Common.Enums;

namespace Project.Service.Service.DocumentTrackingBookManager
{
    public class DocumentTrackingBookService(IUnitOfWork unitOfWork, IDocumentProcessService documentProcessService, INotificationService notificationService, IDocumentStatusManager documentStatusManager, IFileService fileService) : IDocumentTrackingBookService
    {
      
        public async Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model, int userId)
        {
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == model.DocumentId).Include(d => d.DocumentTransfer).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document not found.");
                }
                else if(document.Security == null || document.Security == 0)
                {
                    return Result<DocumentTrackingBook>.Failure("The document has not been assigned a security level.");
                }

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                        .Where(ds => ds.DocumentId == model.DocumentId && ds.UserId == userId && !ds.IsDeleted)
                        .OrderByDescending(ds => ds.ModifiedDate)
                        .FirstOrDefaultAsync();

                if (documentShare == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document share not found for this user.");
                }

                var trackingBook = await unitOfWork.TrackingBookRepository.GetByIdAsync(model.TrackingBookId);
                if (trackingBook == null)
                {
                    return Result<DocumentTrackingBook>.Failure("Tracking book not found.");
                }
                // Check if the document is already in the tracking book
                var documentTrackingBookExist = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == model.DocumentId && dtb.TrackingBookId == model.TrackingBookId && !dtb.IsDeleted).FirstOrDefaultAsync();
                if (documentTrackingBookExist != null)
                {
                    return Result<DocumentTrackingBook>.Failure("Document already in the tracking book.");
                }

                if (document.Status == DocumentStatus.Signed)
                {
                    var documentTrackingBook = new DocumentTrackingBook
                    {
                        DocumentId = model.DocumentId,
                        TrackingBookId = model.TrackingBookId,
                        CreatedBy = userId,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                        ModifiedBy = userId,
                        ModifiedDate = DateTime.Now,
                        NumberPage = model.NumberPage,
                        Signer = model.Signer,
                        ValueReferenceNumber = model.ValueRefernceNumber
                    };
                    unitOfWork.DocumentTrackingBookRepository.Add(documentTrackingBook);
                    
                    var updateModel = new DocumentProcessUpdateModel
                    {
                        DocumentShareId = documentShare.Id,
                        Request = "Đã thêm vào sổ công văn"
                    };
                    var resultProcess = await documentProcessService.UpdateDocumentProcess(updateModel);

                    await documentStatusManager.UpdateStatusDocument(document.Id, DocumentStatus.SaveTrackingBook);
                    await unitOfWork.SaveChangesAsync();
                    return Result<DocumentTrackingBook>.Success(documentTrackingBook);
                }
                else
                {
                    return Result<DocumentTrackingBook>.Failure("Document is not signed.");
                }
            }
            catch (Exception ex)
            {
                return Result<DocumentTrackingBook>.Failure($"Failed when store document go inti tracking book {ex.Source}");
            }
        }

        public async Task<Result<bool>> UpdateDocumentTrackingBook(DocumentTrackingBookUpdateModel model)
        {
            try
            {
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == model.DocumentId && !dtb.IsDeleted)
                    .FirstOrDefaultAsync();
                if(documentTrackingBook == null)
                {
                    return Result<bool>.Failure("Document tracking book not found.");
                }
                var receivers = model.Receivers ?? new List<ReceiverInfoModel>();
                documentTrackingBook.ReceiversInfor = JsonConvert.SerializeObject(receivers);
                documentTrackingBook.PublishDate = model.PublishDate;
                documentTrackingBook.ModifiedDate = DateTime.Now;
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed when update document into document tracking book {ex.Message}");
            }
        }
        public async Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId)
        {
            try
            {
                var count = await unitOfWork.DocumentTrackingBookRepository
                    .GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId && !dtb.IsDeleted)
                    .CountAsync();

                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Lỗi khi đếm DocumentTrackingBooks: {ex.Message}");
            }
        }

        public async Task<Result<bool>> StoreDocumentArriveIntoTrackingBook(int documentId, int trackingBook, int createdBy)
        {
            try
            {
                // Gộp thành 1 truy vấn: lấy Document và DocumentTransfer cùng lúc
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.DocumentTransfer)
                    .Include(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync(d => d.Id == documentId);
                if(document == null)
                {
                    return Result<bool>.Failure("Document not found.");
                }

                if(document.DocumentTransfer == null)
                {
                    return Result<bool>.Failure("Document does not have associated transfer information.");
                }

                                // Tạo ReceiversInfor từ dữ liệu trong DocumentTransfer
                var receiversInfo = new List<ReceiverInfoModel>();
                
                // Chuẩn bị danh sách IDs để query tên
                var deptIds = new List<int>();
                var userIds = new List<int>();
                
                if (!string.IsNullOrEmpty(document.DocumentTransfer.DepartmentIds))
                {
                    deptIds = document.DocumentTransfer.DepartmentIds.Split(',')
                        .Where(id => !string.IsNullOrEmpty(id))
                        .Select(int.Parse)
                        .ToList();
                }
                
                if (!string.IsNullOrEmpty(document.DocumentTransfer.UserIds))
                {
                    userIds = document.DocumentTransfer.UserIds.Split(',')
                        .Where(id => !string.IsNullOrEmpty(id))
                        .Select(int.Parse)
                        .ToList();
                }
                
                // Query tất cả tên departments và users một lần
                var departmentNames = new Dictionary<int, string>();
                var userNames = new Dictionary<int, string>();
                
                if (deptIds.Any())
                {
                    var departments = await unitOfWork.DepartmentRepository.GetQuery()
                        .Where(d => deptIds.Contains(d.Id))
                        .Select(d => new { d.Id, d.Name })
                        .ToListAsync();
                    
                    departmentNames = departments.ToDictionary(d => d.Id, d => d.Name);
                }
                
                if (userIds.Any())
                {
                    var users = await unitOfWork.AppUserRepository.GetQuery()
                        .Where(u => userIds.Contains(u.Id))
                        .Select(u => new { u.Id, u.FullName, u.DeptId })
                        .ToListAsync();
                    
                    userNames = users.ToDictionary(u => u.Id, u => u.FullName);
                    
                    // Lấy thêm department IDs của users để query tên departments
                    var userDeptIds = users.Select(u => u.DeptId).Distinct().ToList();
                    if (userDeptIds.Any())
                    {
                        var userDepartments = await unitOfWork.DepartmentRepository.GetQuery()
                            .Where(d => userDeptIds.Contains(d.Id))
                            .Select(d => new { d.Id, d.Name })
                            .ToListAsync();
                        
                        var userDeptNames = userDepartments.ToDictionary(d => d.Id, d => d.Name);
                        
                        // Cập nhật userNames dictionary để chứa cả user info
                        var userInfos = users.ToDictionary(u => u.Id, u => new { u.FullName, u.DeptId });
                        
                        // Tạo receiver cho từng user với đầy đủ thông tin
                        foreach (var userId in userIds)
                        {
                            if (userInfos.TryGetValue(userId, out var userInfo))
                            {
                                receiversInfo.Add(new ReceiverInfoModel
                                {
                                    Type = "user",
                                    UserId = userId,
                                    UserNames = userNames.GetValueOrDefault(userId),
                                    DepartmentId = userInfo.DeptId,
                                    DepartmentNames = userDeptNames.GetValueOrDefault((int)userInfo.DeptId)
                                });
                            }
                        }
                        
                        // Bỏ qua phần tạo user receivers ở dưới vì đã tạo ở đây rồi
                        userIds.Clear();
                    }
                }
                
                // Tạo receiver cho từng department
                foreach (var deptId in deptIds)
                {
                    receiversInfo.Add(new ReceiverInfoModel
                    {
                        Type = "department",
                        DepartmentId = deptId,
                        DepartmentNames = departmentNames.GetValueOrDefault(deptId)
                    });
                }

        
                // Lấy SymbolNumber theo flow: DocumentTransfer -> Document gốc -> DocumentTrackingBook
                var documentTransfer = await unitOfWork.DocumentTransferRepository.GetQuery()
                    .Where(dt => dt.Id == document.DocumentTransfer.Id)
                    .Include(dt => dt.Documents)
                    .ThenInclude(d => d.DocumentTrackingBooks)
                    .FirstOrDefaultAsync();

                // Lấy document gốc (document được gửi đi)
                var originalDocumentId = documentTransfer?.DocumentId;
                
                // Lấy SymbolNumber từ DocumentTrackingBook của document gốc
                var symbolNumber = "N/A";
                int numberPage = 0;
                if (originalDocumentId.HasValue)
                {
                    var originalTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                        .Where(dtb => dtb.DocumentId == originalDocumentId.Value)
                        .FirstOrDefaultAsync();
                    
                    symbolNumber = originalTrackingBook?.ValueReferenceNumber ?? "N/A";
                    numberPage = (int)originalTrackingBook.NumberPage;

                }
                

                var newDocument = new DocumentTrackingBook
                {
                    TrackingBookId = trackingBook,
                    DocumentId = documentId,
                    ArriveDate = document.DocumentTransfer.CreatedDate,
                    ReceiversInfor = JsonConvert.SerializeObject(receiversInfo),
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy, // Set ModifiedBy để thỏa mãn constraint
                    CreatedDate = DateTimeOffset.UtcNow,
                    ModifiedDate = DateTimeOffset.UtcNow,
                    SymbolNumber = symbolNumber,
                    Signer = document.DocumentTransfer.Signer,
                    NumberPage = numberPage
                    
                };
                unitOfWork.DocumentTrackingBookRepository.Add(newDocument);

                await documentStatusManager.UpdateStatusDocument(documentId, DocumentStatus.SaveTrackingBook);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when saving document into tracking book: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy document tracking book với thông tin chi tiết
        /// </summary>
        /// <param name="trackingBookId">ID của tracking book (null để lấy tất cả)</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <param name="pageIndex">Số trang</param>
        /// <returns>Danh sách document tracking book với thông tin chi tiết</returns>
        public async Task<Result<List<DocumentTrackingBookListViewModel>>> GetAllDocumentTrackingBooksAsync(int pageSize, int pageIndex)
        {
            try
            {
                // Xây dựng query với filter theo trackingBookId nếu có
                var query = unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => !dtb.IsDeleted);
                
           

                // Đếm tổng số bản ghi
                var totalCount = await query.CountAsync();

                // Áp dụng pagination
                var documentTrackingBooks = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Include(dtb => dtb.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(dtb => dtb.Document)
                        .ThenInclude(d => d.Organization)
                    .Include(dtb => dtb.TrackingBook) // Include thêm thông tin tracking book
                    .OrderByDescending(dtb => dtb.CreatedDate) // Sắp xếp theo thời gian tạo mới nhất
                    .ToListAsync();

                if (documentTrackingBooks == null || !documentTrackingBooks.Any())
                {
                    return Result<List<DocumentTrackingBookListViewModel>>.Success(new List<DocumentTrackingBookListViewModel>());
                }

                // Chuyển đổi sang ViewModel
                var viewModels = new List<DocumentTrackingBookListViewModel>();
                int sequenceNumber = (pageIndex - 1) * pageSize + 1; // Tính số thứ tự

                foreach (var dtb in documentTrackingBooks)
                {
                    // Lấy file paths
                    var filePaths = new List<string>();
                    if (dtb.Document?.FileUploads != null)
                    {
                        filePaths = dtb.Document.FileUploads.Select(f => f.Path).ToList();
                    }

                    // Lấy thông tin user tạo công văn
                    var creator = await unitOfWork.AppUserRepository.GetByIdAsync(dtb.CreatedBy);

                    var viewModel = new DocumentTrackingBookListViewModel
                    {

            
               
                        // Trích yếu (từ Document)
                        Summary = dtb.Document?.Summary,
                        
                        // Số ký hiệu (từ DocumentTrackingBook)
                        ValueReferenceNumber = dtb.ValueReferenceNumber,
                        
                        // Ngày ban hành (từ DocumentTrackingBook)
                        PublishDate = dtb.PublishDate,
                        
                        // Ngày soạn thảo (từ Document)
                        CreatedDate = dtb.Document?.CreatedDate ?? DateTimeOffset.UtcNow,
                        
                        // Đơn vị soạn thảo (từ Document)
                        OrganizationId = dtb.Document?.OrganizationId ?? 0,
                        OrganizationName = dtb.Document?.Organization?.Name,

                        DepartmentId = dtb.Document?.DeptId ?? 0,
                        DepartmentName = dtb.Document?.Department?.Name,

                        // Files (từ Document - FileUploads)
                        FilePaths = filePaths,

                        // Thông tin bổ sung
                        DocumentId = dtb.DocumentId,
                        TrackingBookId = dtb.TrackingBookId,
                        Signer = dtb.Signer,
                        NumberPage = dtb.NumberPage,
                        
                        // Thông tin user tạo công văn
                        CreatedBy = dtb.CreatedBy,

                    };

                    viewModels.Add(viewModel);
                }

                return Result<List<DocumentTrackingBookListViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentTrackingBookListViewModel>>.Failure($"Lỗi khi lấy danh sách document tracking book: {ex.Message}");
            }
        }

        public async Task<Result<bool>> PublishDocumentTrackingBook(int documentId, int userId)
        {
            try
            {
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery(dtb => dtb.DocumentId == documentId && !dtb.IsDeleted).FirstOrDefaultAsync();
                if(documentTrackingBook == null)
                {
                    return Result<bool>.Failure("Document tracking book not found.");
                }
                documentTrackingBook.PublishDate = DateTime.Now;
                documentTrackingBook.ModifiedDate = DateTime.Now;
                documentTrackingBook.ModifiedBy = userId;
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Lỗi khi xuất bản document tracking book: {ex.Message}");
        }
        }

        public async Task<Result<StampInfoModel>> GetStampInfoAsync(int documentId)
        {
            try
            {
                // Get document information with file uploads
                var document = await unitOfWork.DocumentRepository.GetQuery()
                    .Include(d => d.FileUploads)
                    .Where(d => d.Id == documentId && !d.IsDeleted)
                    .FirstOrDefaultAsync();

                if (document == null)
                {
                    return Result<StampInfoModel>.Failure("Document not found.");
                }

                // Get main file (not related file) - main file has IsRelatedDoc = false
                var mainFile = document.FileUploads?.FirstOrDefault(f => !f.IsRelatedDoc);
                if (mainFile == null)
                {
                    return Result<StampInfoModel>.Failure("Main file not found for this document.");
                }

                // Get document tracking book information
                var documentTrackingBook = await unitOfWork.DocumentTrackingBookRepository.GetQuery()
                    .Where(dtb => dtb.DocumentId == documentId && !dtb.IsDeleted)
                    .FirstOrDefaultAsync();

                var result = new StampInfoModel
                {
                    DocumentId = documentId,
                    FileId = mainFile.Id,
                    Status = document.Status,
                    ValueReferenceNumber = documentTrackingBook?.ValueReferenceNumber
                };

                return Result<StampInfoModel>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<StampInfoModel>.Failure($"Lỗi khi lấy thông tin document tracking book: {ex.Message}");
            }
        }
    }
}
