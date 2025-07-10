using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Service.Service.DocumentShareManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public class DocumentProcessService(IUnitOfWork unitOfWork, IDocumentShareService documentShareService) : IDocumentProcessService
    {
        public async Task<Result<bool>> ProcessDocumentAsync(int documentId, int userId, Project.Data.Enum.DocumentProcess status)
        {
            try
            {
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    UserId = userId,
                    Status = status,
                    ModifiedDate = DateTime.UtcNow

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                await documentShareService.HandleDocument(documentId, "Đã xử lý");
                return Result<bool>.Success(true);
            }
            catch(Exception ex)
            {
                return Result<bool>.Failure($"Error: {ex.Message}");
            }
        }

       
    }
}
