using Project.Data.Entity;
using Project.Model.Model.SignDocumentModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.Service.Service.SignNowManager
{
    public interface ISignNowService
    {
        Task<Result<string>> GetAccessToken();
        Task<Result<string>> UploadFileToSignNowAsync(int fileId, int documentId, int createdBy);
        Task<Result<JsonElement>> GetSignatureDocumentSignNow(string documentSignId);
        Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(string documentSignNowId, int userId);
        Task<Result<string>> DownloadDocumentFromSignNow(string signNowDocumentID, int fileId);
        Task<Result<bool>> CheckExistSignature(string signNowDocumentId);
        Task<Result<bool>> CreateWebhookAsync(string signNowDocumentId);
        Task<Result<SignDocument>> GetSignDocumentInDatabase(string documentSignNowId);
        Task<Result<string>> CheckSignatureAndDownloadAsync(string signNowDocumentId);
        Task<Result<(byte[] encryptedContent, string fileName)>> DownloadEncryptedDocumentFromSignNow(string signNowDocumentID, int fileId);

    }
}
