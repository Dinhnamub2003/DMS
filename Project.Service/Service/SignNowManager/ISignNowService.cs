using Project.Data.Entity;
using Project.Model.Model.SignDocumentModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.SignNowManager
{
    public interface ISignNowService
    {
        Task<Result<string>> GetAccessToken();
        Task<Result<string>> UploadFileToSignNowAsync(int fileId, int documentId, int createdBy);
        Task<Result<SignDocument>> GetDocumentSignNow(int documentId);
        Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(int documentId, int userId);

    }
}
