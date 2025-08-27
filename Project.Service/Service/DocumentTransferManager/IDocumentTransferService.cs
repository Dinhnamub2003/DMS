using OfficeOpenXml.Table.PivotTable;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentTransferManager
{
    public interface IDocumentTransferService
    {
        Task<Result<List<DocumentTransfer>>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy);
        Task<Result<List<DocumentTransferViewModel>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex);
        Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex);
        Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int workflowId, int created);
        Task<Result<DocumentTransferDetailViewModel>> GetInforDocumentToStoreTrackingBook(int documentId, int userId);
        Task<Result<DocumentShareViewModel>> GetDetailDocumentTransfer(int documentId, int userId);

    }
}
