using OfficeOpenXml.Table.PivotTable;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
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
        Task<Result<DocumentTransfer>> CreateDocumentTransferAsync(DocumentTransferAddModel documentTransfer, int createdBy);
        Task<Result<DocumentTransfer>> GetDocumentTransferByIdAsync(int id);
        Task<Result<Document>> GetDocumentByDocumentTransferId(int id);
        Task<Result<List<DocumentTransfer>>> GetDocumentTransfersByUserAsync(int userId, int pageSize, int pageIndex);
        Task<Result<List<DocumentTransfer>>> GetDocumentTransfersCreatedAsync(int created, int pageSize, int pageIndex);
        Task<Result<bool>> AcceptDocumentTransfer(int documentTransferId, int created);
    }
}
