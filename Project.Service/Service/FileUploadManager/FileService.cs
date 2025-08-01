using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FileUploadModel;
using Project.Service.Service.EncryptManager;
using Project.Shared.Common;
using System;
using System.IO;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.FileUploadManager
{
    public class FileService : IFileService
    {
        private readonly BlobContainerClient _containerClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptService _encryptService;
        public FileService(IConfiguration configuration, IUnitOfWork unitOfWork, IEncryptService encryptService)
        {
            try
            {
                string connectionString = configuration["AzureBlob:ConnectionString"];
                string containerName = configuration["AzureBlob:Container"];
                _containerClient = new BlobContainerClient(connectionString, containerName);
                _containerClient.CreateIfNotExists();
                _unitOfWork = unitOfWork;
                _encryptService = encryptService;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khởi tạo Azure Blob container client", ex);
            }

            _unitOfWork = unitOfWork;
            _encryptService = encryptService;
        }

        public async Task<string> SaveEncryptedFileToDiskAsync(byte[] content, string originalFileName)
        {
            try
            {
                var extension = Path.GetExtension(originalFileName);
                var uniqueName = $"{Guid.NewGuid()}{extension}.enc";
                var blobClient = _containerClient.GetBlobClient(uniqueName);

                using var stream = new MemoryStream(content);
                await blobClient.UploadAsync(stream, overwrite: true);

                return uniqueName;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lưu  encrypted file to blob storage", ex);
            }
        }

        public async Task<byte[]> DownloadEncryptedFileAsync(string blobName)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(blobName);

                if (!await blobClient.ExistsAsync())
                    throw new FileNotFoundException($"Blob '{blobName}' not found.");

                using var ms = new MemoryStream();
                await blobClient.DownloadToAsync(ms);
                return ms.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi downloading encrypted file '{blobName}'", ex);
            }
        }

        public async Task<(byte[] content, string contentType, string fileName)> DownloadDecryptedFileAsync(FileUpload file, EncryptionService encryptionService)
        {
            try
            {
                if (file == null || string.IsNullOrEmpty(file.Path) || string.IsNullOrEmpty(file.EncryptedKey))
                    throw new ArgumentException("Invalid file metadata for decryption");

                var encryptedBytes = await DownloadEncryptedFileAsync(file.Path);
                var encryptedBase64 = Encoding.UTF8.GetString(encryptedBytes);
                var keyBytes = encryptionService.StringToKey(file.EncryptedKey);
                var originalBytes = encryptionService.DecryptFromBase64(encryptedBase64, keyBytes);

                string fileName = "unknown.file";
                if (!string.IsNullOrEmpty(file.EncryptedFileName))
                {
                    try
                    {
                        var fileNameBytes = encryptionService.DecryptFromBase64(file.EncryptedFileName, keyBytes);
                        fileName = Encoding.UTF8.GetString(fileNameBytes);
                    }
                    catch
                    {
                        fileName = "error-decoding-name.file";
                    }
                }

                var contentType = GetContentType(fileName);
                return (originalBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi decrypting file", ex);
            }
        }

        public async Task<(byte[] encryptedContent, string contentType, string fileName)> DownloadEncryptedFileWithMetadataAsync(FileUpload file, EncryptionService encryptionService)
        {
            try
            {
                if (file == null || string.IsNullOrEmpty(file.Path) || string.IsNullOrEmpty(file.EncryptedKey))
                    throw new ArgumentException("Invalid file metadata");

                // Tải file encrypted từ Azure (không giải mã content)
                var encryptedBytes = await DownloadEncryptedFileAsync(file.Path);
                
                // Giải mã tên file để có tên file gốc và content type
                var keyBytes = encryptionService.StringToKey(file.EncryptedKey);
                string fileName = "encrypted-file.enc";
                
                if (!string.IsNullOrEmpty(file.EncryptedFileName))
                {
                    try
                    {
                        var fileNameBytes = encryptionService.DecryptFromBase64(file.EncryptedFileName, keyBytes);
                        fileName = Encoding.UTF8.GetString(fileNameBytes);
                        // Thêm .enc extension để chỉ rõ đây là file encrypted
                        fileName = $"{fileName}.enc";
                    }
                    catch
                    {
                        fileName = "error-decoding-name.enc";
                    }
                }

                var contentType = "application/octet-stream"; // Encrypted file nên dùng binary content type
                return (encryptedBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi downloading encrypted file with metadata", ex);
            }
        }

        private string GetContentType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".txt" => MediaTypeNames.Text.Plain,
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" or ".tif" => "image/tiff",
                ".rtf" => "application/rtf",
                ".csv" => "text/csv",
                ".xml" => "application/xml",
                ".html" or ".htm" => "text/html",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".7z" => "application/x-7z-compressed",
                _ => "application/pdf" // Default to PDF for SignNow compatibility
            };
        }

        public async Task<Result<bool>> AddNewFileVersionAsync(int fileId, IFormFile newFile)
        {
            try
            {
                var existingFile = await _unitOfWork.FileUploadRepository
                    .GetByIdAsync(fileId);

                if (existingFile == null)
                    return Result<bool>.Failure("File không tồn tại.");

                var documentId = existingFile.DocumentId;
                var isRelatedDoc = existingFile.IsRelatedDoc;

                // Lấy danh sách file cùng loại để tính version
                var sameTypeFiles = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .Where(f => f.DocumentId == documentId && f.IsRelatedDoc == isRelatedDoc)
                    .ToListAsync();

                string newVersion = "1.0";
                if (sameTypeFiles.Any())
                {
                    var latest = sameTypeFiles
                        .Select(f => f.Version)
                        .OrderByDescending(v => Version.Parse(v))
                        .FirstOrDefault();

                    newVersion = GetNextVersion(latest);
                }

                // Mã hóa
                var key = _encryptService.GenerateKey();
                var keyString = _encryptService.KeyToString(key);

                using var ms = new MemoryStream();
                await newFile.CopyToAsync(ms);
                var contentBytes = ms.ToArray();

                var encryptedBase64 = _encryptService.EncryptToBase64(contentBytes, key);
                var encryptedBytes = Encoding.UTF8.GetBytes(encryptedBase64);
                var encryptedFileName = _encryptService.EncryptToBase64(Encoding.UTF8.GetBytes(newFile.FileName), key);

                var filePath = await SaveEncryptedFileToDiskAsync(encryptedBytes, newFile.FileName);

                var newFileVersion = new FileUpload
                {
                    DocumentId = documentId,
                    Version = newVersion,
                    Path = filePath,
                    FileSize = newFile.Length,
                    IsEncryptedFile = true,
                    EncryptedKey = keyString,
                    EncryptedFileName = encryptedFileName,
                    IsRelatedDoc = isRelatedDoc,
                    CreatedDate = DateTime.UtcNow
                };

                _unitOfWork.FileUploadRepository.Add(newFileVersion);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Lỗi: {ex.Message}");
            }
        }



        private string GetNextVersion(string currentVersion)
        {
            var parts = currentVersion.Split('.');
            if (parts.Length == 2 && int.TryParse(parts[0], out int major) && int.TryParse(parts[1], out int minor))
            {
                return $"{major}.{minor + 1}";
            }
            return "1.0";
        }
        public async Task<Result<List<FileUploadViewModel>>> GetFileVersionsByDocumentAndType(int documentId, bool isRelated)
        {
            try
            {
                var files = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .Where(f => f.DocumentId == documentId && f.IsRelatedDoc == isRelated)
                    .ToListAsync();

                var result = new List<FileUploadViewModel>();

                foreach (var file in files)
                {
                    var key = _encryptService.StringToKey(file.EncryptedKey);
                    var fileName = Encoding.UTF8.GetString(_encryptService.DecryptFromBase64(file.EncryptedFileName, key));

                    result.Add(new FileUploadViewModel
                    {
                        FileName = fileName,
                        Version = file.Version,
                        FileSize = file.FileSize,
                        CreatedDate = file.CreatedDate,
                        IsRelated = file.IsRelatedDoc
                    });
                }

                return Result<List<FileUploadViewModel>>.Success(
                    result.OrderBy(f => f.FileName).ThenBy(f => Version.Parse(f.Version)).ToList()
                );
            }
            catch (Exception ex)
            {
                return Result<List<FileUploadViewModel>>.Failure($"Error: {ex.Message}");
            }
        }


        public async Task<Result<List<FileUploadViewModel>>> GetLatestFilesByDocumentAsync(int documentId, bool isRelated)
        {
            try
            {
                var files = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .Where(f => f.DocumentId == documentId && f.IsRelatedDoc == isRelated)
                    .ToListAsync();

                var fileInfos = new List<(FileUpload file, string originalFileName)>();

                foreach (var file in files)
                {
                    try
                    {
                        var key = _encryptService.StringToKey(file.EncryptedKey);
                        var decryptedFileNameBytes = _encryptService.DecryptFromBase64(file.EncryptedFileName, key);
                        var fileName = Encoding.UTF8.GetString(decryptedFileNameBytes);

                        fileInfos.Add((file, fileName));
                    }
                    catch
                    {
                        // Bỏ qua file không giải mã được
                    }
                }

                var latestFiles = fileInfos
                    .GroupBy(f => f.originalFileName)
                    .Select(g => g.OrderByDescending(f => f.file.CreatedDate).First())
                    .OrderByDescending(f => f.file.CreatedDate) // Sắp xếp toàn bộ kết quả
                    .ToList();

                var result = latestFiles.Select(f => new FileUploadViewModel
                {
                    FileName = f.originalFileName,
                    Version = f.file.Version,
                    FileSize = f.file.FileSize,
                    CreatedDate = f.file.CreatedDate,
                    IsRelated = f.file.IsRelatedDoc
                }).ToList();

                return Result<List<FileUploadViewModel>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<FileUploadViewModel>>.Failure($"Error: {ex.Message}");
            }
        }





        public async Task<Result<bool>> DeleteFileFromBlobAsync(string blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
                return Result<bool>.Failure("Blob name error.");

            try
            {
                // Xóa trên Azure Blob
                var blobClient = _containerClient.GetBlobClient(blobName);
                bool blobDeleted = await blobClient.DeleteIfExistsAsync();

                // Xóa trong DB nếu tồn tại
                var fileEntity = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .FirstOrDefaultAsync(f => f.Path == blobName);

                if (fileEntity != null)
                {
                    _unitOfWork.FileUploadRepository.Delete(fileEntity);
                    await _unitOfWork.SaveChangesAsync();
                }

                return blobDeleted
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Blob not exist.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when delete blob: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteMultipleFilesFromBlobAsync(List<string> blobNames)
        {
            if (blobNames == null || !blobNames.Any())
                return Result<bool>.Failure("Don't have file to delete.");

            try
            {
                foreach (var blobName in blobNames)
                {
                    if (string.IsNullOrWhiteSpace(blobName))
                        continue;

                    var blobClient = _containerClient.GetBlobClient(blobName);
                    await blobClient.DeleteIfExistsAsync();

                    var fileEntity = await _unitOfWork.FileUploadRepository.GetQuery().FirstOrDefaultAsync(f => f.Path == blobName);

                    if (fileEntity != null)
                    {
                        _unitOfWork.FileUploadRepository.Delete(fileEntity);
                    }
                }
                await _unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when delete: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateEncryptedBlobFileByIdAsync(int fileId, byte[] newEncryptedContent)
        {
            if (newEncryptedContent == null || newEncryptedContent.Length == 0)
                return Result<bool>.Failure("New file content is empty.");

            try
            {
                // Lấy thông tin file từ DB (gồm tên đã mã hóa)
                var fileEntity = await _unitOfWork.FileUploadRepository.GetQuery(f => f.Id == fileId && !f.IsDeleted)
                    .FirstOrDefaultAsync();

                if (fileEntity == null)
                    return Result<bool>.Failure("File record not found in database.");

                var encryptedBlobName = fileEntity.Path; 
                var blobClient = _containerClient.GetBlobClient(encryptedBlobName);

                // Kiểm tra tồn tại trên Blob
                if (!await blobClient.ExistsAsync())
                    return Result<bool>.Failure("Encrypted blob file does not exist in storage.");

                // Ghi đè nội dung đã mã hóa mới
                using var stream = new MemoryStream(newEncryptedContent);
                await blobClient.UploadAsync(stream, overwrite: true);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error updating encrypted file: {ex.Message}");
            }
        }

    }
}
