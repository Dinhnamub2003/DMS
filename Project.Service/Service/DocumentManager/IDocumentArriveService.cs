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
    public interface IDocumentArriveService
    {

        Task<Result<bool>> StoreDocumentArrive(DocumentArriveAddModel document, int userId);
        Task HandleFileUpload(Document document, IFormFile file, bool isRelated, int userId);
        Task HandleFileUploadUnEncrypt(Document document, IFormFile file, bool isRelated, int userId);
        Task<Result<DocumentArriveViewModel>> GetDocumentById(int documentId, int userId);
        Task<Result<List<DocumentArriveViewModel>>> GetAllDocumentByUser(int userId, int pageIndex, int pageSize);
        Task<Result<PaginatedList<DocumentArriveViewModel>>> SearchDocuments(DocumentArriveFilterModel filter, int created);
    }
}
