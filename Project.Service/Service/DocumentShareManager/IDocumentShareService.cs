using Azure.Core;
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
        Task<Result<bool>> SubmitDocument( DocumentShareAddModel model, int createdBy);
        Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(int userId , int pageSize, int pageIndex);
        Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId, int userId);
        Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsByMe(int createdBy, int pageSize, int pageIndex);
        Task<Result<DocumentShareViewModel>> GetDetailSharedDocumentByMe(int createdBy, int documentId);
        Task<Result<bool>> FinishDocument(int documentId);
        Task<Result<bool>> RecallDocumentShared(int documentId);
        Task<Result<bool>> SendBackDocument(DocumentShareAddModel model, int created);
        Task<Result<bool>> SendRequestFeedBack(DocumentShareAddModel model, int createdBy);
        Task<Result<bool>> SubmitForSign(DocumentShareAddModel model, int createdBy);
        Task<Result<bool>> PublishDocument(DocumentShareAddModel model, int createdBy);
        Task<Result<bool>> ForwardDocument(DocumentShareAddModel model, int createdBy);
        Task<Result<List<DocumentShareViewModel>>> GetListDocumentProcessingAsync(int created, int pageSize, int pageIndex);
        Task<Result<List<DocumentShareViewModel>>> GetListDocumentFinishedAsync(int created, int pageSize, int pageIndex);
        Task<Result<List<DocumentShareViewModel>>> GetListDocumentPendingAsync(int created, int pageSize, int pageIndex);

        Task<Result<DocumentSharedAccessModel>> GetDocumentSharedAccessAsync(int created, int documentSharedId);
        Task<Result<PaginatedList<DocumentShareViewModel>>> SearchDocuments(DocumentShareFilterModel filter, int created);

    }
}
