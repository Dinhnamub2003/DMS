using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Shared.Common;


namespace Project.Service.Service.DocumentTrackingBookManager
{
    public interface IDocumentTrackingBookService
    {

        Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model, int userId);
        Task<Result<bool>> UpdateDocumentTrackingBook(DocumentTrackingBookUpdateModel model);
        
        //Task<Result<DocumentTrackingBookViewModel>> CreateDocumentTrackingBook(DocumentTrackingBookAddModel documentTrackingBook);
        //Task<Result<DocumentTrackingBookViewModel>> GetDocumentTrackingBookById(int Id);

        //Task<Result<DocumentTrackingBook>> StoreDocument
		Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId);
        Task<Result<bool>> StoreDocumentArriveIntoTrackingBook(int documentId, int trackingBook, int userId);
    }
}
