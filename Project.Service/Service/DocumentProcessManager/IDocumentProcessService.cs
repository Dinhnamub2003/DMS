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


        Task<Result<bool>> AcceptDocument(int documentId, int created, string request);
        Task<Result<bool>> RejectDocument(int documentId, int created, string request);
       


    }
}
