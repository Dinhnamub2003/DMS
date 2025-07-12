using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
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
        public Task<Result<List<DocumentDraftViewModel>>> GetListDocumentDraftByUser(int userId)
        {
            try
            {
                var drafts = unitOfWork.DocumentProcessRepository.GetQuery()
                    .Include(dp => dp.Document)
                    .Where(dp => dp.UserId == userId && dp.Status == Data.Enum.DocumentProcess.Draft)
                    .Select(dp => new DocumentDraftViewModel
                    {
                        Status = EnumHelper.GetDisplayName(dp.Status),
                        CategoryName = dp.Document.Category.Name,
                        DepartmentName = dp.Document.Department.Name,
                        OrganizationName = dp.Document.Organization.Name,
                        Summary = dp.Document.Summary,
                        Type = EnumHelper.GetDisplayName(dp.Document.Type),
                        Ugency = EnumHelper.GetDisplayName(dp.Document.Urgency),
                        ProcessingEndDate = dp.Document.ProcessingEndDate.HasValue
                            ? dp.Document.ProcessingEndDate.Value.ToString("dd-MM-yyyy HH:mm:ss")
                            : null,
                        CreatedDate = dp.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")
                    }).ToList();
                return Task.FromResult(Result<List<DocumentDraftViewModel>>.Success(drafts));
            }
            catch (Exception ex)
            {
                return Task.FromResult(Result<List<DocumentDraftViewModel>>.Failure($"Error: {ex.Message}"));
            }
        }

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

        public Task<Result<bool>> SaveDraftDocument(int documentId, int userId)
        {
            try
            {
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    UserId = userId,
                    Status = Data.Enum.DocumentProcess.Draft,
                    CreatedDate = DateTime.UtcNow
                };
                unitOfWork.DocumentProcessRepository.Add(document);
                return unitOfWork.SaveChangesAsync().ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return Result<bool>.Success(true);
                    }
                    else
                    {
                        return Result<bool>.Failure("Failed to save draft document.");
                    }
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(Result<bool>.Failure($"Error: {ex.Message}"));
            }
        }
    }
}
