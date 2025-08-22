using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using Project.Shared.Common.Enums;

namespace Project.Service.Service.DocumentTrackingBookManager
{
    public class DocumentTrackingBookService(IUnitOfWork unitOfWork, INotificationService notificationService, IDocumentStatusManager documentStatusManager) : IDocumentTrackingBookService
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

                if (document.Status == DocumentStatus.Published)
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
                    await unitOfWork.SaveChangesAsync();


                    await notificationService.CreateNotificationAsync(
                        userId,
                        NotificationType.DocumentUpdate,
                        $"Công văn đã lưu vào sổ: {document.DocumentName}",
                        userId,
                        document.Id,
                        "Document"
                    );
                    await unitOfWork.SaveChangesAsync();
                    await documentStatusManager.UpdateStatusDocument(document.Id, DocumentStatus.SaveTrackingBook);
                    await unitOfWork.SaveChangesAsync();
                    return Result<DocumentTrackingBook>.Success(documentTrackingBook);
                }
                else
                {
                    return Result<DocumentTrackingBook>.Failure("Document is not published.");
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

        public async Task<Result<bool>> StoreDocumentArriveIntoTrackingBook(int documentId, int trackingBook, int userId)
        {
            try
            {
                var document = await unitOfWork.DocumentTransferRepository.GetQuery().Include(dt => dt.Documents).FirstOrDefaultAsync(dt => dt.DocumentId == documentId);
                if(document == null)
                {
                    return Result<bool>.Failure("Document not found.");
                }
                var newDocument = new DocumentTrackingBook
                {
                    TrackingBookId = trackingBook,
                    DocumentId = documentId,
                    Signer = document.Signer,
                    ArriveDate = document.CreatedDate
                };
                unitOfWork.DocumentTrackingBookRepository.Add(newDocument);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    userId,
                    NotificationType.DocumentUpdate,
                    $"Công văn đã được cập nhật: {document.Documents.FirstOrDefault()?.DocumentName}",
                    userId,
                    documentId,
                    "Document"
                );
                await unitOfWork.SaveChangesAsync();
                await documentStatusManager.UpdateStatusDocument(documentId, DocumentStatus.SaveTrackingBook);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when saving document into tracking book");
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
                        // Số thứ tự (được tính toán)
                        SequenceNumber = sequenceNumber++,
                        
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

       
    }
}
