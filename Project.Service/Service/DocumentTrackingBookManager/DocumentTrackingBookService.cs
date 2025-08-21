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
      
        public async Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model)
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
                if(document.Status == DocumentStatus.Published)
                {
                var documentTrackingBook = new DocumentTrackingBook
                {
                    DocumentId = model.DocumentId,
                    TrackingBookId = model.TrackingBookId,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false,
                    ModifiedBy = model.CreatedBy,
                    ModifiedDate = DateTime.Now,
                    NumberPage = model.NumberPage,
                    Signer = document?.DocumentTransfer?.Signer
                };

                unitOfWork.DocumentTrackingBookRepository.Add(documentTrackingBook);
                await unitOfWork.SaveChangesAsync();
                

                    await notificationService.CreateNotificationAsync(
                        model.CreatedBy,
                        NotificationType.DocumentUpdate,
                        $"Công văn đã được cập nhật: {document.DocumentName}",
                        model.CreatedBy,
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
                    ValueReferenceNumber = document.SymbolNumber,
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
    }
}
