using Azure.Core;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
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
        Task<Result<bool>> ShareDocumentWithPurpose( DocumentShareAddModel model, int createdBy);
        Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(int userId , int pageSize, int pageIndex);
        Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId, int userId);
        Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsByMe(int createdBy, int pageSize, int pageIndex);
        Task<Result<DocumentShareViewModel>> GetDetailSharedDocumentByMe(int createdBy, int documentId);
        Task<Result<bool>> HandleDocument(int documentId, string status);
        Task<Result<bool>> RecallDocumentShared(int documentId);
       

    }
}
