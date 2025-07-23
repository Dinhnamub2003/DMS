using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public interface IDocumentProcessService
    {
        Task<Result<bool>> ProcessDocumentAsync(int documentId, int userId, Project.Data.Enum.DocumentProcess status);
        Task<Result<bool>> SaveDraftDocument(int documentId, int userId);
        Task<Result<List<DocumentDraftViewModel>>> GetListDocumentDraftByUser(int userId, int pageIndex, int pageSize);

    }
}
