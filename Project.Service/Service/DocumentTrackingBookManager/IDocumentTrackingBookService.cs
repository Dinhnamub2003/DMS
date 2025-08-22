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

        /// <summary>
        /// Lấy document tracking book với thông tin chi tiết
        /// </summary>
        /// <param name="trackingBookId">ID của tracking book (0 để lấy tất cả)</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <param name="pageIndex">Số trang</param>
        /// <returns>Danh sách document tracking book với thông tin chi tiết</returns>
        Task<Result<List<DocumentTrackingBookListViewModel>>> GetAllDocumentTrackingBooksAsync(int pageSize, int pageIndex);
        Task<Result<bool>> PublishDocumentTrackingBook(int documentId, int userId);
        
        
    }
}
