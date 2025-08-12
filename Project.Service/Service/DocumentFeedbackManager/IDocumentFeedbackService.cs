using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.AspNetCore.Http;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.DocumentFeedbackManager
{
    public interface IDocumentFeedbackService
    {
        Task<Result<bool>> CheckExistDocument(int documentId);
        Task<Result<bool>> AddDocumentFeedback(DocumentFeedbackAddModel documentFeedback, int userID);
        Task<Result<bool>> UpdateDocumentFeedback(DocumentFeedbackUpdateModel documentFeedbackUpdateModel, int documentId);
        Task<Result<bool>> DeleteDocumentFeedback(int documentId);
        Task<Result<DocumentFeedbackViewModel>> GetFeedbackById(int documentFeedbackId);
        Task<Result<List<DocumentFeedbackViewModel>>> GetFeedbacksByDocumentId(int documentId);
    }
}
