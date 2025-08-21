using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Shared.Common;


namespace Project.Service.Service.DocumentTrackingBookManager
{
    public interface IDocumentTrackingBookService
    {

        Task<Result<DocumentTrackingBook>> StoreDocumentGoIntoTrackingBook(DocumentTrackingBookAddModel model);
        Task<Result<bool>> UpdateDocumentTrackingBook(DocumentTrackingBookUpdateModel model);
        
    }
}
