using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Enum;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentManager
{
    public class DocumentStatusManager(IUnitOfWork unitOfWork) : IDocumentStatusManager
    {
        public async Task<Result<bool>> UpdateStatusDocument(int docummentId, DocumentStatus status)
        {
            try
            {
                var document = await unitOfWork.DocumentRepository.GetQuery(d => d.Id == docummentId).FirstOrDefaultAsync();
                if (document == null)
                {
                    return Result<bool>.Failure("Document not found");
                }
                document.Status = status;
                unitOfWork.DocumentRepository.Update(document);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when update document status: {ex.Message}");
            }
        }
    }
}
