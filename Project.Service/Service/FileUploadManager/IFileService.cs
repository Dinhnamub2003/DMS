using Microsoft.AspNetCore.Http;
using Project.Data.Entity;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.StamModel;
using Project.Service.Service.EncryptManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.FileUploadManager
{
    public interface IFileService
    {
        Task<string> SaveEncryptedFileToDiskAsync(byte[] content, string originalFileName);
        Task<string> SaveUnEncryptedFileToDiskAsync(byte[] content, string originalFileName);
        Task<byte[]> DownloadEncryptedFileAsync(string path);
        Task<(byte[] content, string contentType, string fileName)> DownloadDecryptedFileAsync(FileUpload file, EncryptionService encryptionService);
        Task<string> GetDecryptedFileSasUrlAsync(FileUpload file, EncryptionService encryptionService);
        Task<Result<bool>> AddNewFileVersionAsync(int fileId, IFormFile newFile, int userId,bool isEncrypt);
        Task<Result<List<FileUploadViewModel>>> GetFileVersionsByDocumentAndType(int documentId, bool isRelated, int userId);
        Task<Result<List<FileUploadViewModel>>> GetLatestFilesByDocumentAsync(int documentId, bool isRelated, int userId);
        Task<Result<bool>> DeleteFileFromBlobAsync(string blobName, int userId);
        Task<Result<bool>> DeleteMultipleFilesFromBlobAsync(List<string> blobNames, int userId);
        Task<Result<bool>> UpdateEncryptedBlobFileByIdAsync(int fileId, byte[] newEncryptedContent);
        Task<Result<bool>> UpdateEncryptedBlobFileByIdAsync(int fileId, byte[] newEncryptedContent, string newFileName);
        Task<Result<string>> GenerateFilePreviewUrlAsync(int fileId);
        Task<Result<string>> GenerateBlobSasUrlTempAsync(IFormFile file);
        

    }
}
