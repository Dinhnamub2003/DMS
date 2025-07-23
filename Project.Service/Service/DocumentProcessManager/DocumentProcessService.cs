using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public class DocumentProcessService(IUnitOfWork unitOfWork, IDocumentShareService documentShareService, IMapper mapper) : IDocumentProcessService
    {
        public async Task<Result<List<DocumentDraftViewModel>>> GetListDocumentDraftByUser(int userId, int pageIndex, int pageSize)
        {
            try
            {
                var query = unitOfWork.DocumentProcessRepository.GetQuery()
                   .Include(dp => dp.Document)
                     .ThenInclude(d => d.Category)
                   .Include(dp => dp.Document)
                     .ThenInclude(d => d.Department)
                   .Include(dp => dp.Document)
                     .ThenInclude(d => d.Organization)
                   .Where(dp => dp.UserId == userId && dp.Status == Data.Enum.DocumentProcess.Draft);

                var pageEntities = await PaginatedList<DocumentProcess>.CreateAsync(query, pageIndex, pageSize);

                if (!pageEntities.Any())
                {
                    return Result<List<DocumentDraftViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }

                var viewModels = pageEntities.Select(dp => new DocumentDraftViewModel
                {
                    Status = EnumHelper.GetDisplayName(dp.Status),
                    CategoryName = dp.Document.Category.Name,
                    DepartmentName = dp.Document.Department.Name,
                    OrganizationName = dp.Document.Organization.Name,
                    Summary = dp.Document.Summary,
                    Type = EnumHelper.GetDisplayName(dp.Document.Type),
                    Ugency = EnumHelper.GetDisplayName(dp.Document.Urgency),
                    ProcessingEndDate = dp.Document.ProcessingEndDate?.ToString("dd-MM-yyyy HH:mm:ss"),
                    CreatedDate = dp.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")
                }).ToList();

                return Result<List<DocumentDraftViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentDraftViewModel>>.Failure($"Lỗi: {ex.Message}");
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
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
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
                    CreatedDate = DateTime.Now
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
                        return Result<bool>.Failure("Lỗi khi lưu nháp công văn.");
                    }
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(Result<bool>.Failure($"Lỗi: {ex.Message}"));
            }
        }
    }
}
