using Project.Data.Entity;
using Project.Data.Enum;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentHistoryManager
{
    public interface IDocumentHistoryService
    {
        Task<Result<bool>> CreateHistoryAsync(int documentId, int actionId,string createdByName, List<string>? toSomebody = null);
    }
}
