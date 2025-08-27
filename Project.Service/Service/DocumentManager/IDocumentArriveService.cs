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

        Task<Result<Document>> StoreDocumentArrive(DocumentArriveAddModel document, int userId);
        Task HandleFileUpload(Document document, IFormFile file, bool isRelated, int userId);
        Task HandleFileUploadUnEncrypt(Document document, IFormFile file, bool isRelated, int userId);
        Task<Result<DocumentArriveDetailViewModel>> GetDocumentById(int documentId, int userId);
        Task<Result<List<DocumentArriveListViewModel>>> GetAllDocumentArriveByCreated(DocumentFilterModel filter, int userId);


    }
}
