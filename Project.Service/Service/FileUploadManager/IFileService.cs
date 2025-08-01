using Microsoft.AspNetCore.Http;
using Project.Data.Entity;
using Project.Model.Model.FileUploadModel;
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
        Task<byte[]> DownloadEncryptedFileAsync(string path);
        Task<(byte[] content, string contentType, string fileName)> DownloadDecryptedFileAsync(FileUpload file, EncryptionService encryptionService);
        Task<(byte[] encryptedContent, string contentType, string fileName)> DownloadEncryptedFileWithMetadataAsync(FileUpload file, EncryptionService encryptionService);
        Task<Result<bool>> AddNewFileVersionAsync(int fileId, IFormFile newFile);
        Task<Result<List<FileUploadViewModel>>> GetFileVersionsByDocumentAndType(int documentId, bool isRelated);
        Task<Result<List<FileUploadViewModel>>> GetLatestFilesByDocumentAsync(int documentId, bool isRelated);
        Task<Result<bool>> DeleteFileFromBlobAsync(string blobName);
        Task<Result<bool>> DeleteMultipleFilesFromBlobAsync(List<string> blobNames);
        Task<Result<bool>> UpdateEncryptedBlobFileByIdAsync(int fileId, byte[] newEncryptedContent);
    }
}
