using Microsoft.AspNetCore.Http;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FilterModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentManager
{
    public interface IDocumentGoService
    {
        Task<Result<DocumentGoViewModel>> GetDocumentById(int documentId);
        Task<Result<List<DocumentGoViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize);
        Task<Result<List<DocumentGoViewModel>>> GetAllDocumentCreated(int created, int pageIndex, int pageSize);
        Task<Result<bool>> UpdateDocumentAsync(DocumentGoUpdateModel document, int userId);
        Task<Result<bool>> DeleteDocument(int documentId);
        Task<Result<Document>> AddDocumentAsync(DocumentGoAddModel model, int userId);
        Task HandleFileUpload(Document document, IFormFile file, bool isRelated);
        Task<Result<Document>> SubmitDocumentAsync(DocumentGoAddModel model, DocumentShareAddModel shareModel, int userId);
        Task<Result<Document>> SendRequestFeedBackDocument(DocumentGoAddModel model, DocumentShareAddModel shareModel, int userId);
        Task<Result<PaginatedList<DocumentGoViewModel>>> SearchDocuments(DocumentGoFilterModel filter, int created);

    }
}
