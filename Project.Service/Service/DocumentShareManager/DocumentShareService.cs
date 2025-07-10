using AutoMapper;
using Azure.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentShareManager
{
    public class DocumentShareService(IUnitOfWork unitOfWork,
       IMapper mapper, IFileService fileUploadService) : IDocumentShareService
    {
        
        public async Task<Result<bool>> ShareDocumentWithPurpose( List<int> userIds,int documentId,int createdBy,SharePurpose purpose, string requestComment)
        {
            try
            {
                bool isEditable = false;
                bool isDeletable = false;

                // Nếu chuyển xử lý thì cấp toàn quyền
                if (purpose == SharePurpose.Forward)
                {
                    isEditable = true;
                    isDeletable = true;
                }

                var sharedList = userIds.Select(userId => new DocumentShared
                {
                    CreatedBy = createdBy,
                    DocumentId = documentId,
                    UserId = userId,
                    IsViewable = true,
                    IsEditable = isEditable,
                    IsDeletable = isDeletable,
                    Request = requestComment,
                    Purpose = purpose,
                    CreatedDate = DateTime.Now,
                    Status = "Chưa xử lý"
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();


                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error: {ex.Message}");
            }
        }
        public async Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(int userId)
        {
            try
            {
                var sharedList = await unitOfWork.DocumentShareRepository
                    .GetQuery()
                    .Where(ds => ds.UserId == userId)
                    .ToListAsync();

                var createdByIds = sharedList.Select(s => s.CreatedBy).Distinct().ToList();

                var senders = await unitOfWork.AppUserRepository
                    .GetQuery()
                    .Where(u => createdByIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => u.FullName);

                var viewModels = mapper.Map<List<DocumentShareViewModel>>(sharedList);

                foreach (var item in viewModels)
                {
                    var shared = sharedList.FirstOrDefault(s => s.DocumentId == item.DocumentId);
                    if (shared != null && senders.TryGetValue(shared.CreatedBy, out var fullName))
                    {
                        item.CreatedUserName = fullName;
                    }
                    else
                    {
                        item.CreatedUserName = "Unknow";
                    }
                }


                return Result<List<DocumentShareViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentShareViewModel>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<Result<bool>> HandleDocument(int documentId, string status)
        {
            try
            {
                var document = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.Id == documentId);
                if (document == null)
                {
                    return Result<bool>.Failure($"Document  with ID {documentId} not found");

                }

                document.Status = status;
                document.ModifiedDate = DateTime.Now;

                unitOfWork.DocumentShareRepository.Update(document);
                unitOfWork.SaveChanges();


                return Result<bool>.Success(true);

            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error handle Document: {ex.Message}");
            }

        }

        public async Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId)
        {
            try
            {
                var documentShared = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);

                if (documentShared == null)
                    return Result<DocumentShareViewModel>.Failure("Not found document shared for you");

                // Lấy người chia sẻ
                var sender = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == documentShared.CreatedBy)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync();
                if(documentShared.Status == "Chưa xử lý")
                {
                    documentShared.Status = "Đang xử lý";
                    unitOfWork.DocumentShareRepository.Update(documentShared);
                    await unitOfWork.SaveChangesAsync();
                }
          


                var documentViewModel = mapper.Map<DocumentShareViewModel>(documentShared);
                documentViewModel.CreatedUserName = !string.IsNullOrEmpty(sender) ? sender : "Unknow";

                // Lấy file
                var mainFilesResult = await fileUploadService.GetLatestFilesByDocumentAsync(documentId, false);
                var relatedFilesResult = await fileUploadService.GetLatestFilesByDocumentAsync(documentId, true);

                documentViewModel.MainFiles = mainFilesResult.IsSuccess ? mainFilesResult.Data : [];
                documentViewModel.RelatedFiles = relatedFilesResult.IsSuccess ? relatedFilesResult.Data : [];

                // Lấy trạng thái xử lý từ bảng DocumentProcess
                var processEnum = await unitOfWork.DocumentProcessRepository.GetQuery()
                    .Where(p => p.DocumentId == documentId )
                    .OrderByDescending(p => p.ModifiedDate)
                    .Select(p => p.Status)
                    .FirstOrDefaultAsync();

                documentViewModel.ProcessStatus = EnumHelper.GetDisplayName(processEnum);

                return Result<DocumentShareViewModel>.Success(documentViewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentShareViewModel>.Failure($"Error when shared document: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RecallDocumentShared(int documentId)
        {
            try
            {
                var document = await unitOfWork.DocumentShareRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);
                if (document == null)
                {
                    return Result<bool>.Failure($"Document with ID {documentId} not found");
                }
                // Xóa tất cả bản ghi chia sẻ của tài liệu này
                var sharedDocuments = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(d => d.DocumentId == documentId && d.Status == "Chưa xử lý")
                    .ToListAsync();
                if (sharedDocuments.Count == 0)
                {
                    return Result<bool>.Failure($"No shared documents found for document ID {documentId}");
                }
                unitOfWork.DocumentShareRepository.DeleteRange(sharedDocuments);
                await unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch(Exception ex)
            {
                return Result<bool>.Failure($"Error when recall document shared: {ex.Message}");
            }
        }
    }
}
