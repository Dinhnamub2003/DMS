using AutoMapper;
using Azure.Core;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Paginiated;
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

        public async Task<Result<bool>> ShareDocumentWithPurpose(DocumentShareAddModel model)
        {
            try
            {
                if (model.UserIds == null || !model.UserIds.Any())
                {
                    return Result<bool>.Failure("Danh sách người dùng không được để trống.");
                }
                // Nếu là hành động Gửi lại
                if (model.Purpose == SharePurpose.SendBack)
                {
                    foreach (var userId in model.UserIds)
                    {
                        // Tìm bản ghi trước đó mà người đó gửi cho mình, đang xử lý
                        var sharedEntry = await unitOfWork.DocumentShareRepository.GetQuery()
                            .FirstOrDefaultAsync(d =>
                                d.DocumentId == model.DocumentId &&
                                d.UserId == model.CreatedBy &&         // người gửi cũ
                                d.CreatedBy == userId &&              // mình là người nhận
                                d.Purpose == SharePurpose.RequestFeedback &&
                                d.Status == "Đang xử lý");

                        if (sharedEntry != null)
                        {
                            sharedEntry.Status = "Đã xử lý";
                            sharedEntry.ModifiedDate = DateTime.Now;
                            sharedEntry.ModifiedBy = model.CreatedBy;

                            unitOfWork.DocumentShareRepository.Update(sharedEntry);
                        }
                    }
                }
                var sharedList = model.UserIds.Select(userId => new DocumentShared
                {
                    DocumentId = model.DocumentId,
                    CreatedBy = model.CreatedBy,
                    UserId = userId,
                    IsViewable = model.IsViewable,
                    IsEditable = model.IsEditable,
                    IsDeletable = model.IsDeletable,
                    Request = model.Request,
                    Purpose = model.Purpose,
                    CreatedDate = DateTime.Now,
                    Status = "Chưa xử lý"
                }).ToList();

                unitOfWork.DocumentShareRepository.AddRange(sharedList);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsForUserAsync(int userId, int pageSize, int pageIndex)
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

                var pageEntities = await PaginatedList<DocumentShared>.CreateAsync(
                       sharedList.AsQueryable(),
                       pageIndex,
                       pageSize
                   );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<DocumentShareViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }
                var pageViewModels = new PaginatedList<DocumentShareViewModel>(
                    mapper.Map<List<DocumentShareViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );

                return Result<List<DocumentShareViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentShareViewModel>>.Failure($"Lỗi: {ex.Message}");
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
                    return Result<bool>.Failure($"Không tìm thấy công văn:  {documentId} ");

                }

                document.Status = status;
                document.ModifiedDate = DateTime.Now;

                unitOfWork.DocumentShareRepository.Update(document);
                unitOfWork.SaveChanges();


                return Result<bool>.Success(true);

            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi xử lý công văn: {ex.Message}");
            }

        }

        public async Task<Result<DocumentShareViewModel>> GetSharedDocumentById(int documentId, int userId)
        {
            try
            {
                var documentShared = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Include(d => d.Document)
                        .ThenInclude(d => d.FileUploads)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId &&  d.UserId == userId);

                if (documentShared == null)
                    return Result<DocumentShareViewModel>.Failure("Không tìm thấy công văn nào chia sẻ với bạn");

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
                return Result<DocumentShareViewModel>.Failure($"Lỗi khi chia sẻ công văn: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RecallDocumentShared(int documentId)
        {
            try
            {
           
                var documentStatus = await unitOfWork.DocumentProcessRepository.GetQuery()
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);

                if (documentStatus == null || !documentStatus.Status.Equals("Chưa xử lý"))
                {
                    return Result<bool>.Failure("Công văn đang trong quá trình xử lý hoặc không tìm thấy");
                }

                // Lấy danh sách chia sẻ chưa xử lý
                var sharedDocuments = await unitOfWork.DocumentShareRepository.GetQuery()
                    .Where(d => d.DocumentId == documentId && d.Status == "Chưa xử lý")
                    .ToListAsync();

                if (!sharedDocuments.Any())
                {
                    return Result<bool>.Failure($"Không tìm thấy công văn: {documentId}");
                }

                unitOfWork.DocumentShareRepository.DeleteRange(sharedDocuments);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi khi thu hồi công văn: {ex.Message}");
            }
        }


        public async Task<Result<List<DocumentShareViewModel>>> GetSharedDocumentsByMe(int createdBy, int pageSize, int pageIndex)
        {
            try
            {
                var sharedList = await unitOfWork.DocumentShareRepository
                    .GetQuery()
                    .Where(ds => ds.CreatedBy == createdBy)
                    .ToListAsync();
                var pageEntities = await PaginatedList<DocumentShared>.CreateAsync(
                       sharedList.AsQueryable(),
                       pageIndex,
                       pageSize
                   );
                // Chuyển đổi sang ViewModel
                if (pageEntities == null || !pageEntities.Any())
                {
                    return Result<List<DocumentShareViewModel>>.Failure("Không có công văn nào được tìm thấy.");
                }
                var pageViewModels = new PaginatedList<DocumentShareViewModel>(
                    mapper.Map<List<DocumentShareViewModel>>(pageEntities),
                    pageEntities.TotalPages,
                    pageEntities.PageIndex,
                    pageSize
                );

                var viewModels =  mapper.Map<List<DocumentShareViewModel>>(sharedList);
                return Result<List<DocumentShareViewModel>>.Success(pageViewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentShareViewModel>>.Failure($"Lỗi khi lấy danh sách: {ex.Message}");
            }
        }

        public async Task<Result<DocumentShareViewModel>> GetDetailSharedDocumentByMe(int createdBy, int documentId)
        {
            try
            {
                // Lấy danh sách chia sẻ do người dùng tạo
                var sharedList = await unitOfWork.DocumentShareRepository
                    .GetQuery()
                    .Where(ds => ds.CreatedBy == createdBy && ds.Document.Id == documentId)
                    .ToListAsync();

                if (sharedList.Count == 0)
                    return Result<DocumentShareViewModel>.Failure($"Không tìm thấy công văn nào ");

                // Dùng bản ghi đầu tiên để lấy các thông tin chung (DocumentId, Status,...)
                var firstShared = sharedList.First();

                var viewModel = mapper.Map<DocumentShareViewModel>(firstShared);

                // Lấy danh sách UserId được chia sẻ đến
                var sharedToUserIds = sharedList.Select(x => x.UserId).Distinct().ToList();

                // Truy vấn tên người dùng
                var userNames = await unitOfWork.AppUserRepository
                    .GetQuery()
                    .Where(u => sharedToUserIds.Contains(u.Id))
                    .Select(u => u.FullName)
                    .ToListAsync();

                viewModel.SharedToUserNames = userNames;

                return Result<DocumentShareViewModel>.Success(viewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentShareViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }

     
    }
}
