using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Helper;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.Paginiated;
using Project.Service.Service.UserManager;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentProcessManager
{
    public class DocumentProcessService(IUnitOfWork unitOfWork, INotificationService notificationService, ILogger<DocumentProcessService> logger) : IDocumentProcessService
    {
        public  async Task<Result<bool>> AcceptDocument(int documentId, int created, string request)
        {
            logger.LogInformation("Starting to accept document {DocumentId} by user {CreatedBy}", documentId, created);
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .Include(ds => ds.Document)
               .Include(ds => ds.User)
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if(documentShare.Status != Data.Enum.DocumentShareStatus.Processing)
                {
                    return Result<bool>.Failure("Document is not in processing status");    
                }

                // Lấy thông tin người dùng
                var currentUser = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == created)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync() ?? "Unknown User";

                var document = new DocumentProcess
                {
                    DocumentName = documentShare.Document.DocumentName,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    DocumentShareId = documentShare.Id,
                    UserName = currentUser, // Người gửi (người accept)
                    TargetName = documentShare.Document.DocumentName, // Tên document được accept
                    Request = request, // Lý do/ghi chú
                    CreatedBy = created,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                };

                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();

                // Tạo notification cho người tạo document
                await notificationService.CreateNotificationAsync(
                    documentShare.CreatedBy, // Gửi thông báo cho người tạo document
                    NotificationType.DocumentAccept,
                    $"Công văn {document.DocumentName} đã được chấp nhận bởi {currentUser}.",
                    created,
                    documentId,
                    "Document"
                );

                logger.LogInformation("Successfully accepted document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }


        public async Task<Result<bool>> RejectDocument(int documentId, int created, string request)
        {
            logger.LogInformation("Starting to reject document {DocumentId} by user {CreatedBy}", documentId, created);
            try
            {

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                .Include(ds => ds.Document)
                .Include(ds => ds.User)
                .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if (documentShare.Status != Data.Enum.DocumentShareStatus.Processing)
                {
                    return Result<bool>.Failure("Document is not in processing status");
                }

                // Lấy thông tin người dùng
                var currentUser = await unitOfWork.AppUserRepository.GetQuery()
                    .Where(u => u.Id == created)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync() ?? "Unknown User";

                var document = new DocumentProcess
                {
                    DocumentName = documentShare.Document.DocumentName,
                    Status = Data.Enum.ProcessStatus.Rejected,
                    DocumentShareId = documentShare.Id,
                    UserName = currentUser, // Người gửi (người reject)
                    TargetName = documentShare.Document.DocumentName, // Tên document bị reject
                    Request = request, // Lý do/ghi chú
                    CreatedBy = created,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                };

                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();

                // Tạo notification cho người tạo document
                await notificationService.CreateNotificationAsync(
                    documentShare.CreatedBy, // Gửi thông báo cho người tạo document
                    NotificationType.DocumentReject,
                    $"Công văn {document.DocumentName} đã bị từ chối bởi {currentUser}.",
                    created,
                    documentId,
                    "Document"
                );

                logger.LogInformation("Successfully rejected document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error rejecting document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

       
    }
}
