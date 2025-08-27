using Project.Data.Entity;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.StamModel;
using Project.Shared.Common;


namespace Project.Service.Service.DocumentTrackingBookManager
{
    public interface IDocumentTrackingBookService
    {

        Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model, int userId);
        Task<Result<bool>> UpdateDocumentTrackingBook(DocumentTrackingBookUpdateModel model);
        Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId);
        Task<Result<bool>> StoreDocumentArriveIntoTrackingBook(string sequenceNumber, int documentId, int trackingBook, int userId, string receiversInfoJson);
        Task<Result<List<DocumentTrackingBookListViewModel>>> GetAllDocumentTrackingBooksAsync(int pageSize, int pageIndex);
        Task<Result<bool>> PublishDocumentTrackingBook(int documentId, int userId);
        Task<Result<StampInfoModel>> GetStampInfoAsync(int documentId);
        Task<Result<DocumentTrackingBookDetailViewModel>> GetDocumentTrackingBookDetail(int documentId, int userId);

        
    }
}
