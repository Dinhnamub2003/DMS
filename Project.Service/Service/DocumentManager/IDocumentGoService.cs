using Microsoft.AspNetCore.Http;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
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
        Task<Result<bool>> UpdateDocument(DocumentGoViewModel document);
        Task<Result<bool>> DeleteDocument(int documentId);
        Task<Result<bool>> AddDocument(DocumentGoAddModel document, int userId);
        Task HandleFileUpload(Document document, IFormFile file, bool isRelated);
    }
}
