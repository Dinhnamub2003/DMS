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

    }
}
