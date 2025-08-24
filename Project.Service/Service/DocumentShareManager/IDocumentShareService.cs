using Azure.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentShareManager
{
    public interface IDocumentShareService
    {
        Task<Result<bool>> SubmitDocumentGo( DocumentShareAddModel model, int createdBy);
        Task<Result<bool>> SubmitDocumentArrive(DocumentShareAddModel model, int createdBy);
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(DocumentShareFilterModel model, int userId);
        
        Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId);
        
        Task<Result<PaginatedList<DocumentShareViewModel>>> GetSharedDocumentsByMe(DocumentShareFilterModel model, int createdBy);
        
        Task<Result<DocumentShareViewModel>> GetDetailSharedDocumentByMe(int createdBy, int documentId);

        Task<Result<bool>> FinishDocument(int documentShareId);

        Task<Result<bool>> SendBackDocument(DocumentShareAddModel model, int created);
  
        Task<Result<List<DocumentGoListModel>>> GetListDocumentByStatusAsync(DocumentShareFilterModel filter);
        
        Task<Result<DocumentSharedAccessModel>> GetDocumentSharedAccessGoAsync(int created, int documentSharedId);
        Task<Result<DocumentSharedAccessModel>> GetDocumentSharedAccessArriveAsync(int created, int documentSharedId);

        Task<Result<bool>> UpdateStatusToProcessing(int userId, int documentId);
    }
}
