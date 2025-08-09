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
        public  async Task<Result<bool>> AcceptDocument(int documentId, int created)
        {
            logger.LogInformation("Starting to accept document {DocumentId} by user {CreatedBy}", documentId, created);
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if(documentShare.Status != Data.Enum.DocumentShareStatus.Processing)
                {
                    return Result<bool>.Failure("Document is not in processing status");    
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                logger.LogInformation("Successfully accepted document {DocumentId} by user {CreatedBy}", documentId, created);
                await notificationService.CreateNotificationAsync(
                   created,
                   NotificationType.DocumentSendBack,
                   $"Công văn {document.DocumentId} đã được gửi lại.",
                   created,
                   document.DocumentId,
                   "Document"
               );
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error accepting document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        

        public async Task<Result<bool>> ProcessDocumentAsync(int documentId, int created, Project.Data.Enum.ProcessStatus status)
        {
            logger.LogInformation("Starting to process document {DocumentId} by user {CreatedBy} with status {Status}", documentId, created, status);
            try
            {
                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
               .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                logger.LogInformation("Successfully processed document {DocumentId} by user {CreatedBy} with status {Status}", documentId, created, status);
                return Result<bool>.Success(true);
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Error processing document {DocumentId} by user {CreatedBy}", documentId, created);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RejectDocument(int documentId, int created)
        {
            logger.LogInformation("Starting to reject document {DocumentId} by user {CreatedBy}", documentId, created);
            try
            {

                var documentShare = await unitOfWork.DocumentShareRepository.GetQuery()
                .FirstOrDefaultAsync(x => x.DocumentId == documentId && x.UserId == created);

                if (documentShare == null)
                {
                    return Result<bool>.Failure("Not found document");
                }
                if (documentShare.Status != Data.Enum.DocumentShareStatus.Processing)
                {
                    return Result<bool>.Failure("Document is not in processing status");
                }
                var document = new DocumentProcess
                {
                    DocumentId = documentId,
                    Status = Data.Enum.ProcessStatus.Accepted,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = created,
                    DocumentShareId = documentShare.Id

                };
                unitOfWork.DocumentProcessRepository.Add(document);
                await unitOfWork.SaveChangesAsync();
                logger.LogInformation("Successfully rejected document {DocumentId} by user {CreatedBy}", documentId, created);
                await notificationService.CreateNotificationAsync(
                   created,
                   NotificationType.DocumentReject,
                   $"Công văn {document.DocumentId} đã bị từ chối.",
                   created,
                   document.DocumentId,
                   "Document");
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
