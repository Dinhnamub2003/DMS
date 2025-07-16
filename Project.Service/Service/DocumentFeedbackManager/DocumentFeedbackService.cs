using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Word;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.Validation;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentFeedbackManager
{
    public class DocumentFeedbackService(
       IUnitOfWork unitOfWork,
       IMapper mapper) : IDocumentFeedbackService
    {
        public async Task<Result<bool>> AddDocumentFeedback(DocumentFeedbackAddModel documentFeedback)
        {
            try
            {
                var feedback = new DocumentFeedback
                {
                    Content = documentFeedback.Content,
                    UserId = documentFeedback.UserId,
                    DocumentId = documentFeedback.DocumentId,
                    CreatedDate = DateTime.Now,
                };
                unitOfWork.DocumentFeedbackRepository.Add(feedback);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteDocumentFeedback(int documentId)
        {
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

                feedback.IsDeleted = true;
                unitOfWork.DocumentFeedbackRepository.Update(feedback);
                await unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error retrieving feedback: {ex.Message}");
            }
        }

        public async Task<Result<DocumentFeedbackViewModel>> GetFeedbackById(int documentFeedbackId)
        {
            try
            {
                var feedback = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                    .Include(f => f.Document)
                    .FirstOrDefaultAsync(f => f.Id == documentFeedbackId);

                if (feedback == null)
                {
                    return Result<DocumentFeedbackViewModel>.Failure($"Document feedback with ID {documentFeedbackId} not found");
                }
                var feedbackViewModel = mapper.Map<DocumentFeedbackViewModel>(feedback);
                return Result<DocumentFeedbackViewModel>.Success(feedbackViewModel);
            }
            catch (Exception ex)
            {
                return Result<DocumentFeedbackViewModel>.Failure($"Error retrieving feedback: {ex.Message}");
            }
        }


        public async Task<Result<bool>> UpdateDocumentFeedback(DocumentFeedbackUpdateModel documentFeedbackUpdateModel, int documentId)
        {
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

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error retrieving feedback: {ex.Message}");
            }
        }

        public async Task<Result<List<DocumentFeedbackViewModel>>> GetFeedbacksByDocumentId(int documentId)
        {
            try
            {
                var feedbacks = await unitOfWork.DocumentFeedbackRepository.GetQuery()
                    .Include(f => f.User)
                    .Include(f => f.Document)
                    .Where(f => f.DocumentId == documentId && f.IsDeleted == false)
                    .OrderByDescending(f => f.CreatedDate)
                    .ToListAsync();

                var viewModels = mapper.Map<List<DocumentFeedbackViewModel>>(feedbacks);

                return Result<List<DocumentFeedbackViewModel>>.Success(viewModels);
            }
            catch (Exception ex)
            {
                return Result<List<DocumentFeedbackViewModel>>.Failure($"Error retrieving feedback list: {ex.Message}");
            }
        }

    }
}
