using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentHistoryManager
{
    public class DocumentHistoryService(IUnitOfWork unitOfWork) : IDocumentHistoryService
    {
        public async Task<Result<bool>> CreateHistoryAsync(int documentId,int actionId, string createdByName, List<string>? toSomebody = null)
        {
            try
            {
                var history = new DocumentHistory
                {
                    DocumentId = documentId,
                    ActionId = actionId,
                    CreatedByName = createdByName,
                    CreatedDate = DateTime.UtcNow,
                    ToSomebody = toSomebody ?? new List<string>()
                };

                unitOfWork.DocumentHistoryRepository.Add(history);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error: {ex.Message}");
            }
        }

    }
}
