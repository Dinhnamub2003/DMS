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
        Task<Result<bool>> ShareDocumentWithPurpose( List<int> userIds,int documentId,int createdBy,SharePurpose purpose, string requestComment);
        Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(int userId);

        Task<Result<bool>> HandleDocument(int documentId, string status);
        Task<Result<DocumentShareViewModel>>GetSharedDocumentById(int documentId);
        Task<Result<bool>> RecallDocumentShared(int documentId);

    }
}
