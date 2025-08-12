using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.Notifications;
using Project.Shared.Common;
using Project.Shared.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentFeedbackManager
{
    public class DocumentFeedbackService(
       IUnitOfWork unitOfWork,
       IMapper mapper,
       ILogger<DocumentFeedbackService> logger,
       INotificationService notificationService, IDocumentShareService documentShareService) : IDocumentFeedbackService
    {
        public async Task<Result<bool>> AddDocumentFeedback(DocumentFeedbackAddModel documentFeedback, int userID)
        {
            logger.LogInformation("Starting to add document feedback for document {DocumentId} by user {UserId}", documentFeedback.DocumentId, userID);
            await CheckExistDocument(documentFeedback.DocumentId);
            try
            {
                var feedback = new DocumentFeedback
                {
                    Content = documentFeedback.Content,
                    UserId = userID,
                    DocumentId = documentFeedback.DocumentId,
                    CreatedDate = DateTime.Now,
                };
                unitOfWork.DocumentFeedbackRepository.Add(feedback);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    userID,
                    NotificationType.DocumentCreateFeedback,
                    $"Bạn đã gửi phản hồi cho công văn {documentFeedback.DocumentId}",
                    userID,
                    feedback.Id,
                    "DocumentFeedback"
                );
                await documentShareService.FinishDocument(documentFeedback.DocumentId );
                logger.LogInformation("Successfully added document feedback {FeedbackId} for document {DocumentId} by user {UserId}", feedback.Id, documentFeedback.DocumentId, userID);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding document feedback for document {DocumentId} by user {UserId}", documentFeedback.DocumentId, userID);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteDocumentFeedback(int documentId)
        {
            logger.LogInformation("Starting to delete document feedback {FeedbackId}", documentId);
            await CheckExistDocument(documentId);
            try
            {
                var feedback = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                .Include(f => f.Document)
                    .FirstOrDefaultAsync(f => f.Id == documentId);

                if (feedback == null)
                {
                    return Result<bool>.Failure($"Không tìm thấy feedback");
                }

                feedback.IsDeleted = true;
                unitOfWork.DocumentFeedbackRepository.Update(feedback);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    feedback.UserId,
                    NotificationType.DocumentDeleteFeedback,
                    $"Bạn đã xóa phản hồi cho công văn {feedback.DocumentId}",
                    feedback.UserId,
                    feedback.Id,
                    "DocumentFeedback"
                );
                logger.LogInformation("Successfully deleted document feedback {FeedbackId}", documentId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting document feedback {FeedbackId}", documentId);
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }

        public async Task<Result<DocumentFeedbackViewModel>> GetFeedbackById(int documentFeedbackId)
        {
            logger.LogInformation("Getting document feedback by ID {FeedbackId}", documentFeedbackId);
            try
            {
                var feedback = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                    .Include(f => f.Document)
                    .FirstOrDefaultAsync(f => f.Id == documentFeedbackId);

                if (feedback == null)
                {
                    return Result<DocumentFeedbackViewModel>.Failure($"Không tìm thấy feedback");
                }
                var feedbackViewModel = mapper.Map<DocumentFeedbackViewModel>(feedback);
                logger.LogInformation("Successfully retrieved document feedback {FeedbackId}", documentFeedbackId);
                return Result<DocumentFeedbackViewModel>.Success(feedbackViewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting document feedback {FeedbackId}", documentFeedbackId);
                return Result<DocumentFeedbackViewModel>.Failure($"Lỗi: {ex.Message}");
            }
        }


        public async Task<Result<bool>> UpdateDocumentFeedback(DocumentFeedbackUpdateModel documentFeedbackUpdateModel, int documentId)
        {
            logger.LogInformation("Starting to update document feedback {FeedbackId}", documentId);
            await CheckExistDocument(documentId);
            try
            {
                var feedback = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                    .Include(f => f.Document)
                    .FirstOrDefaultAsync(f => f.Id == documentId);

                if (feedback == null)
                {
                    return Result<bool>.Failure($"Document feedback with ID {documentId} not found");
                }
                var feedbackUpdate = mapper.Map(documentFeedbackUpdateModel, feedback);
                feedbackUpdate.Content = documentFeedbackUpdateModel.Content;
                feedback.ModifiedDate = DateTime.UtcNow;

                unitOfWork.DocumentFeedbackRepository.Update(feedbackUpdate);
                await unitOfWork.SaveChangesAsync();
                await notificationService.CreateNotificationAsync(
                    feedback.UserId,
                    NotificationType.DocumentUpdateFeedback,
                    $"Bạn đã cập nhật phản hồi cho công văn {feedback.DocumentId}",
                    feedback.UserId,
                    feedback.Id,
                    "DocumentFeedback"
                );
                logger.LogInformation("Successfully updated document feedback {FeedbackId}", documentId);
                await documentShareService.FinishDocument(documentId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating document feedback {FeedbackId}", documentId);
                return Result<bool>.Failure($"Error retrieving feedback: {ex.Message}");
            }
        }

        public async Task<Result<List<DocumentFeedbackViewModel>>> GetFeedbacksByDocumentId(int documentId)
        {
            logger.LogInformation("Getting feedbacks for document {DocumentId}", documentId);
            await CheckExistDocument(documentId);
            try
            {
                var feedbacks = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                    .Include(f => f.Document)
                    .Where(f => f.DocumentId == documentId && f.IsDeleted == false)
                    .OrderByDescending(f => f.CreatedDate)
                    .ToListAsync();

                var viewModels = mapper.Map<List<DocumentFeedbackViewModel>>(feedbacks);

                logger.LogInformation("Successfully retrieved {Count} feedbacks for document {DocumentId}", viewModels.Count, documentId);
                return Result<List<DocumentFeedbackViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting feedbacks for document {DocumentId}", documentId);
                return Result<List<DocumentFeedbackViewModel>>.Failure($"Error retrieving feedback list: {ex.Message}");
            }
        }

        public async Task<Result<bool>> CheckExistDocument(int documentId)
        {
            try
            {
                var document = await unitOfWork.DocumentShareRepository.GetQuery().Where(ds => ds.DocumentId == documentId && ds.Purpose == Data.Enum.SharePurpose.RequestFeedback)
                    .FirstOrDefaultAsync();
                if(document == null)
                {
                    return Result<bool>.Failure($"Document not shared yet:");
                }
                return Result<bool>.Success(true);
            }catch(Exception ex)
            {
                return Result<bool>.Failure($"Error when get exist document: {ex.Message}");
            }
        }
    }
}
