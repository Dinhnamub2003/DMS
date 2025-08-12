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
       
        Task<Result<bool>> ConnectiveToSignNow(SingNowConnectiveModel signNowAccount, int createdBy);
        Task<Result<string>> GetAccessToken(int created);
        Task<Result<string>> UploadFileToSignNowAsync(int fileId, int documentId, int createdBy);
        Task<Result<JsonElement>> GetSignatureDocumentSignNow(string documentSignId, int createdBy);
        Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(int documentId,string documentSignNowId, int createdBy);
        Task<Result<string>> DownloadDocumentFromSignNow(string signNowDocumentID, int fileId, int createdBy);
        Task<Result<bool>> CheckExistSignature(string signNowDocumentId, int createdBy);
        Task<Result<SignDocument>> GetSignDocumentInDatabase(string documentSignNowId);
        Task<Result<string>> CheckSignatureAndDownloadAsync(string signNowDocumentId , int createdBy);
        Task<Result<(byte[] encryptedContent, string fileName)>> DownloadEncryptedDocumentFromSignNow(string signNowDocumentID, int fileId, int created);

    }
}
