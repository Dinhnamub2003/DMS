using Project.Data.Entity;
using Project.Shared.Common;
using Project.Model.Model.DocumentTrackingBookModel;


namespace Project.Service.Service.DocumentTrackingBookManager
{
    public interface IDocumentTrackingBookService
    {
        //Task<Result<DocumentTrackingBookViewModel>> CreateDocumentTrackingBook(DocumentTrackingBookAddModel documentTrackingBook);
        //Task<Result<DocumentTrackingBookViewModel>> GetDocumentTrackingBookById(int Id);

        //Task<Result<DocumentTrackingBook>> StoreDocument
		Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId);
    }
}
