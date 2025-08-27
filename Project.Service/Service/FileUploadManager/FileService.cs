using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.StamModel;
using Project.Service.Service.EncryptManager;
using Project.Shared.Common;
using System;
using System.IO;
using System.Net.Mime;
using System.Reflection.PortableExecutable;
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
                string connectionString = configuration["AzureBlob:ConnectionString"] ?? throw new InvalidOperationException("AzureBlob:ConnectionString not configured");
                string containerName = configuration["AzureBlob:Container"] ?? throw new InvalidOperationException("AzureBlob:Container not configured");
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
                var uniqueName = $"{Guid.NewGuid()}{extension}";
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

        public async Task<string> SaveUnEncryptedFileToDiskAsync(byte[] content, string originalFileName)
        {
            try
            {
                var safeFileName = originalFileName.Trim();
                var blobClient = _containerClient.GetBlobClient(safeFileName);

                using var stream = new MemoryStream(content);
                await blobClient.UploadAsync(stream, overwrite: true);

                return safeFileName;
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
                if (file == null || string.IsNullOrEmpty(file.Path))
                    throw new ArgumentException("Invalid file metadata for decryption");

                var encryptedBytes = await DownloadEncryptedFileAsync(file.Path);
                byte[] originalBytes;
                string fileName;
                if (file.IsEncryptedFile)
                {
                    var keyBytes = encryptionService.StringToKey(file.EncryptedKey);

                    // Giải mã nội dung
                    var encryptedBase64 = Encoding.UTF8.GetString(encryptedBytes);
                    originalBytes = encryptionService.DecryptFromBase64(encryptedBase64, keyBytes);

                    // Giải mã tên file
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
                else
                {
                    originalBytes = encryptedBytes;
                    fileName = file.EncryptedFileName ;
                }

                string contentType = GetContentType(fileName);
                return (originalBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi decrypting file", ex);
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
                _ => "application/octet-stream" // Generic binary content instead of PDF
            };
        }


        public async Task<Result<bool>> AddNewFileVersionAsync(int fileId, IFormFile newFile, int userID, bool isEncrypt)
        {
            try
            {
                var existingFile = await _unitOfWork.FileUploadRepository.GetQuery().FirstOrDefaultAsync(f => f.Id == fileId && !f.IsDeleted && f.CreatedBy == userID);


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

                    newVersion = GetNextVersion(latest ?? "1.0");
                }

                string filePath;
                string encryptedFileName = "";
                string encryptedKey = "";
         

                using var ms = new MemoryStream();
                await newFile.CopyToAsync(ms);
                var contentBytes = ms.ToArray();

                if (isEncrypt)
                {
                    var key = _encryptService.GenerateKey();
                    encryptedKey = _encryptService.KeyToString(key);

                    var encryptedBase64 = _encryptService.EncryptToBase64(contentBytes, key);
                    var encryptedBytes = Encoding.UTF8.GetBytes(encryptedBase64);
                    encryptedFileName = _encryptService.EncryptToBase64(Encoding.UTF8.GetBytes(newFile.FileName), key);

                    filePath = await SaveEncryptedFileToDiskAsync(encryptedBytes, newFile.FileName);
                }
                else
                {
                    filePath = await SaveUnEncryptedFileToDiskAsync(contentBytes, newFile.FileName);
                }

                var newFileVersion = new FileUpload
                {
                    DocumentId = documentId,
                    Version = newVersion,
                    Path = filePath,
                    FileSize = newFile.Length,
                    IsEncryptedFile = isEncrypt,
                    EncryptedKey = encryptedKey,
                    EncryptedFileName = newFile.FileName,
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
        public async Task<Result<List<FileUploadViewModel>>> GetFileVersionsByDocumentAndType(int documentId, bool isRelated, int userId)
        {
            try
            {
                var files = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .Where(f => f.DocumentId == documentId && f.IsRelatedDoc == isRelated && f.CreatedBy == userId)
                    .OrderByDescending(f => f.CreatedDate)
                    .ToListAsync();

                var result = new List<FileUploadViewModel>();

                foreach (var file in files)
                {
                    var fileName = file.EncryptedFileName;
                    if (file.IsEncryptedFile)
                    {
                        var key = _encryptService.StringToKey(file.EncryptedKey);
                        fileName = Encoding.UTF8.GetString(_encryptService.DecryptFromBase64(file.EncryptedFileName, key));
                    }


                    result.Add(new FileUploadViewModel
                    {
                        FileName = fileName,
                        Version = file.Version,
                        FileSize = file.FileSize,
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


        public async Task<Result<List<FileUploadViewModel>>> GetLatestFilesByDocumentAsync(int documentId, bool isRelated, int userId)
        {
            try
            {
                var files = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .Where(f => f.DocumentId == documentId && f.IsRelatedDoc == isRelated && f.CreatedBy == userId)
                    .ToListAsync();

                var fileInfos = new List<(FileUpload file, string originalFileName)>();

                foreach (var file in files)
                {
                    try
                    {
                        string fileName;

                        if (file.IsEncryptedFile)
                        {
                            var key = _encryptService.StringToKey(file.EncryptedKey);
                            var decryptedFileNameBytes = _encryptService.DecryptFromBase64(file.EncryptedFileName ?? "", key);
                            fileName = Encoding.UTF8.GetString(decryptedFileNameBytes);
                        }
                        else
                        {
                            // Nếu file không mã hóa, lấy tên từ đường dẫn
                            fileName = Path.GetFileName(file.EncryptedFileName);
                        }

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
                    IsRelated = f.file.IsRelatedDoc
                }).ToList();

                return Result<List<FileUploadViewModel>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<FileUploadViewModel>>.Failure($"Error: {ex.Message}");
            }
        }





        public async Task<Result<bool>> DeleteFileFromBlobAsync(string blobName, int userId)
        {
            if (string.IsNullOrWhiteSpace(blobName))
                return Result<bool>.Failure("Blob name error.");

            try
            {
                // 1. Kiểm tra file trong DB trước
                var fileEntity = await _unitOfWork.FileUploadRepository
                    .GetQuery()
                    .FirstOrDefaultAsync(f => f.Path == blobName && f.CreatedBy == userId);

                if (fileEntity == null)
                    return Result<bool>.Failure("File not found or you don't have permission to delete it.");

                // 2. Xóa trên Azure Blob
                var blobClient = _containerClient.GetBlobClient(blobName);
                bool blobDeleted = await blobClient.DeleteIfExistsAsync();

                // 3. Xóa hoặc soft-delete trong DB
                // Hard delete
                _unitOfWork.FileUploadRepository.Delete(fileEntity);

                // Hoặc soft delete:
                // fileEntity.IsDeleted = true;
                // fileEntity.DeletedDate = DateTime.Now;
                // _unitOfWork.FileUploadRepository.Update(fileEntity);

                await _unitOfWork.SaveChangesAsync();

                // 4. Kết quả
                return blobDeleted
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Blob not exist on storage, but removed from DB.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when delete blob: {ex.Message}");
            }
        }


        public async Task<Result<bool>> DeleteMultipleFilesFromBlobAsync(List<string> blobNames, int userId)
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

                    var fileEntity = await _unitOfWork.FileUploadRepository.GetQuery().FirstOrDefaultAsync(f => f.Path == blobName && f.CreatedBy == userId);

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

        public async Task<Result<bool>> UpdateEncryptedBlobFileByIdAsync(int fileId, byte[] newEncryptedContent, string newFileName)
        {
            if (newEncryptedContent == null || newEncryptedContent.Length == 0)
                return Result<bool>.Failure("New file content is empty.");

            if (string.IsNullOrWhiteSpace(newFileName))
                return Result<bool>.Failure("New file name is required.");

            try
            {
                // Lấy thông tin file từ DB
                var fileEntity = await _unitOfWork.FileUploadRepository.GetQuery(f => f.Id == fileId && !f.IsDeleted)
                    .FirstOrDefaultAsync();

                if (fileEntity == null)
                    return Result<bool>.Failure("File record not found in database.");

                var oldBlobName = fileEntity.Path;
                var newBlobName = newFileName;

                // Nếu tên file thay đổi, cần tạo blob mới và xóa blob cũ
                if (!string.Equals(oldBlobName, newBlobName, StringComparison.OrdinalIgnoreCase))
                {
                    // Tạo blob mới với tên file mới
                    var newBlobClient = _containerClient.GetBlobClient(newBlobName);
                    using var stream = new MemoryStream(newEncryptedContent);
                    await newBlobClient.UploadAsync(stream, overwrite: true);

                    // Xóa blob cũ nếu tạo thành công
                    var oldBlobClient = _containerClient.GetBlobClient(oldBlobName);
                    if (await oldBlobClient.ExistsAsync())
                    {
                        await oldBlobClient.DeleteAsync();
                    }

                    // Cập nhật tên file trong database
                    fileEntity.Path = newBlobName;

                    _unitOfWork.FileUploadRepository.Update(fileEntity);
                    await _unitOfWork.SaveChangesAsync();

                    Console.WriteLine($"[DEBUG] File renamed in Azure Blob: {oldBlobName} -> {newBlobName}");
                }
                else
                {
                    // Tên file không thay đổi, chỉ cập nhật nội dung
                    var blobClient = _containerClient.GetBlobClient(oldBlobName);
                    using var stream = new MemoryStream(newEncryptedContent);
                    await blobClient.UploadAsync(stream, overwrite: true);
                }

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error updating encrypted file with new name: {ex.Message}");
            }
        }

      
     

        public async Task<Result<string>> GenerateFilePreviewUrlAsync(int fileId)
        {
            try
            {
                // Lấy thông tin file từ database
                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (file == null)
                    return Result<string>.Failure("File not found.");

                string blobUrl;
                
                // Nếu file đã mã hóa, giải mã trước khi tạo preview
                if (file.IsEncryptedFile)
                {
                    try
                    {
                        // Sử dụng hàm có sẵn để lấy SAS URL của file đã giải mã
                        blobUrl = await GetDecryptedFileSasUrlAsync(file, (EncryptionService)_encryptService);
                    }
                    catch (Exception ex)
                    {
                        return Result<string>.Failure($"Cannot decrypt file for preview: {ex.Message}");
                    }
                }
                else
                {
                    // File chưa mã hóa, tạo SAS URL trực tiếp
                    var sasUrlResult = await GenerateBlobSasUrlAsync(file.Path, TimeSpan.FromHours(1));
                    if (!sasUrlResult.IsSuccess)
                        return Result<string>.Failure(sasUrlResult.Errors);
                    
                    blobUrl = sasUrlResult.Data;
                }

                // Xác định extension từ tên file gốc (không phải từ Path đã mã hóa)
                var extension = Path.GetExtension(file.Path)?.ToLower();
                string previewUrl;

                 if (extension == ".pdf")
        {
            // Google Drive Viewer cho PDF
            previewUrl = $"https://drive.google.com/viewerng/viewer?embedded=true&url={Uri.EscapeDataString(blobUrl)}";
        }
        else if (extension == ".doc" || extension == ".docx")
        {
            // Google Docs Viewer cho DOC/DOCX
            previewUrl = $"https://docs.google.com/viewer?url={Uri.EscapeDataString(blobUrl)}";
        }
        else if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif")
        {
            // Ảnh: trả về URL trực tiếp để hiển thị trong <img> tag
            // Không cần escape URL vì đây là URL trực tiếp từ Azure
            previewUrl = blobUrl;
        }
        else if (extension == ".xls" || extension == ".xlsx")
        {
            // Google Sheets Viewer cho Excel
            previewUrl = $"https://docs.google.com/spreadsheets/d/1/edit?usp=sharing&url={Uri.EscapeDataString(blobUrl)}";
        }
        else if (extension == ".ppt" || extension == ".pptx")
        {
            // Google Slides Viewer cho PowerPoint
            previewUrl = $"https://docs.google.com/presentation/d/1/edit?usp=sharing&url={Uri.EscapeDataString(blobUrl)}";
        }
        else
        {
            // File không hỗ trợ preview, trả về URL download
            previewUrl = blobUrl;
        }


                return Result<string>.Success(previewUrl);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error generating preview URL: {ex.Message}");
            }
        }

        public async Task<Result<string>> GenerateBlobSasUrlAsync(string blobName, TimeSpan expiry)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(blobName))
                    return Result<string>.Failure("Blob name is required.");

                var blobClient = _containerClient.GetBlobClient(blobName);

                // Kiểm tra file có tồn tại không
                if (!await blobClient.ExistsAsync())
                    return Result<string>.Failure("File not found in blob storage.");

                // Kiểm tra xem container có quyền tạo SAS không
                if (!_containerClient.CanGenerateSasUri)
                    return Result<string>.Failure("Cannot generate SAS URL. Please check Azure Blob Storage configuration.");

                // Tạo SAS token với quyền đọc
                var sasBuilder = new BlobSasBuilder
                {
                    BlobContainerName = _containerClient.Name,
                    BlobName = blobName,
                    Resource = "b", // blob
                    ExpiresOn = DateTimeOffset.UtcNow.Add(expiry)
                };

                // Cấp quyền đọc
                sasBuilder.SetPermissions(BlobSasPermissions.Read);

                // Tạo SAS URL
                var sasUrl = blobClient.GenerateSasUri(sasBuilder).ToString();

                return Result<string>.Success(sasUrl);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error generating SAS URL: {ex.Message}");
            }
        }
        public async Task<Result<string>> GenerateBlobSasUrlTempAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Result<string>.Failure("No file uploaded.");

            try
            {
                // 1. Tạo tên file tạm
                var tempBlobName = $"preview/{file.FileName}";

                // 2. Upload tạm file vào Azure Blob
                var blobClient = _containerClient.GetBlobClient(tempBlobName);
                using (var stream = file.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, overwrite: true);
                }

                // 3. Tạo SAS URL tạm (1 giờ)
                var sasUrlResult = await GenerateBlobSasUrlAsync(tempBlobName, TimeSpan.FromHours(1));
                if (!sasUrlResult.IsSuccess)
                    return Result<string>.Failure(sasUrlResult.Errors);

                var blobUrl = sasUrlResult.Data;

                // 4. Tạo preview URL
                var extension = Path.GetExtension(file.FileName)?.ToLower();
                string previewUrl;
                if (extension == ".pdf")
                {
                    previewUrl = $"https://drive.google.com/viewerng/viewer?embedded=true&url={Uri.EscapeDataString(blobUrl)}";
                }
                else if (extension == ".doc" || extension == ".docx")
                {
                    previewUrl = $"https://docs.google.com/viewer?url={Uri.EscapeDataString(blobUrl)}&embedded=true";
                }
                else
                {
                    return Result<string>.Failure("Unsupported file type for preview.");
                }

                return Result<string>.Success(previewUrl);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error uploading file: {ex.Message}");
            }
        }
        public async Task<string> GetDecryptedFileSasUrlAsync(FileUpload file, EncryptionService encryptionService)
        {
            try
            {
                if (file == null || string.IsNullOrEmpty(file.Path))
                    throw new ArgumentException("Invalid file metadata for decryption");

                // 1. Lấy và giải mã file
                var (originalBytes, _, fileName) = await DownloadDecryptedFileAsync(file, encryptionService);

                // 2. Upload bản giải mã vào Blob Storage tạm
                var tempBlobName = $"decrypted/{fileName}";
                var blobClient = _containerClient.GetBlobClient(tempBlobName);
            
                using (var ms = new MemoryStream(originalBytes))
                {
                    await blobClient.UploadAsync(ms, overwrite: true);
                }

                // 3. Tạo SAS URL (vd: 5 phút)
                var sasUri = blobClient.GenerateSasUri(
                    Azure.Storage.Sas.BlobSasPermissions.Read,
                    DateTimeOffset.UtcNow.AddMinutes(5)
                );

                return sasUri.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo SAS URL cho file giải mã", ex);
            }
        }
      
    }
}
