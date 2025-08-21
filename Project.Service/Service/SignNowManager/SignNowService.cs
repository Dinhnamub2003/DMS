using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Configuration;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.SignDocumentModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Project.Service.Service.SignNowManager
{
    public class SignNowService : ISignNowService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;
        private readonly IFileService _fileService;
        private readonly IEncryptService _encryptService;
        private readonly IDocumentStatusManager _documentStatusManager;
        private readonly IDocumentConversionService _documentConversionService;

        private readonly string _baseUrl;
        private readonly string redirect_url;
        private readonly string webhook_url;

        private DateTime _accessTokenExpiration;
        private string _accessToken;

        public SignNowService(
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IFileService fileService,
            IEncryptService encryptService,
            IDocumentStatusManager documentStatusManager,
            IDocumentConversionService documentConversionService)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
            _fileService = fileService;
            _encryptService = encryptService;
            _documentStatusManager = documentStatusManager;
            _documentConversionService = documentConversionService;
            var signNowConfig = configuration.GetSection("SignNow");
            _baseUrl = signNowConfig["BaseUrl"];
            redirect_url = signNowConfig["RedirectUri"];
            webhook_url = signNowConfig["WebhookUrl"];

            
        }

        public async Task<Result<string>> GetAccessToken(int created)
        {

            try
            {
                var user = await _unitOfWork.SignNowAccountRepository
                    .GetQuery()
                    .FirstOrDefaultAsync(u => u.CreatedBy == created);
                if (user == null)
                {
                    return Result<string>.Failure("SignNow account not found for the specified user. ");
                }
                // Check if token is still valid
                string username = user.UserName;
                string password = user.Password;
                string basicAuthToken = user.AuthorizationCode;
                var tokenUrl = $"{_baseUrl}/oauth2/token";
                var formData = new List<KeyValuePair<string, string>>
                {
                    new("username", username),
                    new("password", password),
                    new("grant_type", "password"),
                    new("scope", "*")
                };

                var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
                {
                    Content = new FormUrlEncodedContent(formData)
                };

                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicAuthToken);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<string>.Failure($"Lỗi lấy token: {response.StatusCode} - {errorContent}");
                }

                var content = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(content);
                var token = jsonDoc.RootElement.GetProperty("access_token").GetString();
                var expiresIn = jsonDoc.RootElement.GetProperty("expires_in").GetInt32();

                _accessToken = token;
                _accessTokenExpiration = DateTime.UtcNow.AddSeconds(expiresIn - 60); // margin to prevent expiry

                return Result<string>.Success(_accessToken);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error when getting access token: {ex.Message}");
            }
        }

        public async Task<Result<string>> UploadFileToSignNowAsync(int fileId, int documentId, int createdBy)
        {
            try
            {
                var tokenResult = await GetAccessToken(createdBy);
                if (!tokenResult.IsSuccess)
                    return Result<string>.Failure(tokenResult.Errors);

                var accessToken = tokenResult.Data;

                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (file == null)
                    return Result<string>.Failure("File not found");

                var (fileBytes, contentType, fileName) =
                    await _fileService.DownloadDecryptedFileAsync(file, (EncryptionService)_encryptService);

                using var content = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(fileBytes);
                var encodeFileName = Uri.EscapeDataString(fileName);
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                content.Add(fileContent, "file", encodeFileName);

                var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/document");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine(await response.Content.ReadAsStringAsync());
                    return Result<string>.Failure($"Upload failed: {response.StatusCode} - {responseBody}");
                }


                var json = JsonDocument.Parse(responseBody);
                var signNowDocId = json.RootElement.GetProperty("id").GetString();

                var signNowDocument = new SignDocument
                {
                    DocumentId = documentId,
                    SingNowDocumentId = signNowDocId,
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.UtcNow,
                    Status = "Chưa ký",
                    isCompleted = false,
                    FileId = fileId
                };

                _unitOfWork.SignDocumentRepository.Add(signNowDocument);
                await _unitOfWork.SaveChangesAsync();

                return Result<string>.Success(signNowDocId);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error during upload: {ex.Message}");
            }
        }

        public async Task<Result<JsonElement>> GetSignatureDocumentSignNow(string documentSignId, int createdBy)
        {
            try
            {
                var tokenResult = await GetAccessToken(createdBy);
                if (!tokenResult.IsSuccess)
                    return Result<JsonElement>.Failure(tokenResult.Errors);

                var accessToken = tokenResult.Data;
                var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/document/{documentSignId}");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<JsonElement>.Failure($"Failed to get document from SignNow. Status: {response.StatusCode}, Content: {errorContent}");
                }

                var content = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                if (!root.TryGetProperty("signatures", out var signaturesElement))
                {
                    return Result<JsonElement>.Failure("No 'signatures' property found.");
                }

                return Result<JsonElement>.Success(signaturesElement.Clone()); // ✅ clone để giữ data
            }
            catch (Exception ex)
            {
                return Result<JsonElement>.Failure($"Error: {ex.Message}");
            }
        }




        public async Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(int documentId, string documentSignNowId, int createdBy)
        {
            try
            {
                var tokenResult = await GetAccessToken(createdBy);
                if (!tokenResult.IsSuccess)
                    return Result<SignNowEmbeddedLinkModel>.Failure($"Error when get access token: {tokenResult.Errors}");

                var accessToken = tokenResult.Data;
                var  redirect_uri = $"{redirect_url}/{documentId}/{documentSignNowId}";

                var requestBody = new
                {
                    redirect_uri,
                    link_expiration = 30
                };

                var requestMessage = new HttpRequestMessage(HttpMethod.Post,
                    $"{_baseUrl}/v2/documents/{documentSignNowId}/embedded-editor");
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                requestMessage.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(requestMessage);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<SignNowEmbeddedLinkModel>.Failure($"Request failed: {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                var jsonDoc = JsonDocument.Parse(responseContent);
                var url = jsonDoc.RootElement
                    .GetProperty("data")
                    .GetProperty("url")
                    .GetString();
                
            
                return Result<SignNowEmbeddedLinkModel>.Success(new SignNowEmbeddedLinkModel
                {
                    Url = url,
                    ExpireInMinutes = 30
                });
            }
            catch (Exception ex)
            {
                return Result<SignNowEmbeddedLinkModel>.Failure($"Error when get embedded link: {ex.Message}");
            }
        }

        public async Task<Result<string>> DownloadDocumentFromSignNow(string signNowDocumentID, int fileId, int createdBy)
        {
            try
            {
                //Get access token
                var tokenResult = await GetAccessToken(createdBy);
                if (!tokenResult.IsSuccess)
                    return Result<string>.Failure($"Error when get access token: {tokenResult.Errors}");

                var accessToken = tokenResult.Data;
                // Get DocumentSignNow Id in database
                var documentSignNow = await _unitOfWork.SignDocumentRepository.GetQuery(d => d.SingNowDocumentId == signNowDocumentID && d.FileId == fileId)
                    .FirstOrDefaultAsync();
                if(documentSignNow == null)
                {
                    return Result<string>.Failure($"Document in SignNow not found:");
                }
                var signNowDocId = documentSignNow.SingNowDocumentId;
                var requestUrl = $"{_baseUrl}/document/{signNowDocumentID}/download?type=collapsed";
                var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<string>.Failure($"Failed to download document from SignNow. Status: {response.StatusCode}, Content: {errorContent}");
                }
                // Get response
                var fileBytes = await response.Content.ReadAsByteArrayAsync();

                // Check exist signature TRƯỚC KHI download và convert
                var existSignature = await GetSignatureDocumentSignNow(signNowDocumentID, createdBy);
                if (!existSignature.IsSuccess)
                {
                    return Result<string>.Failure("Document has not been signed yet");
                }

                //Get existing file 
                var existingFile = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (existingFile == null)
                    return Result<string>.Failure("File not found.");

                // Convert sang PDF nếu cần thiết
                var convertedFileBytes = await ConvertToPdfIfNeededAsync(fileBytes, existingFile);
                if (!convertedFileBytes.IsSuccess)
                {
                    return Result<string>.Failure($"Error converting file to PDF: {convertedFileBytes.Error}");
                }

                // Cập nhật tên file nếu đã convert sang PDF
                string newFileName = existingFile.Path;

                    var originalExtension = Path.GetExtension(existingFile.Path);
                    if (originalExtension.Equals(".doc", StringComparison.OrdinalIgnoreCase) || 
                        originalExtension.Equals(".docx", StringComparison.OrdinalIgnoreCase))
                    {
                        // Thay đổi extension từ .doc/.docx thành .pdf
                        newFileName = Path.ChangeExtension(existingFile.Path, ".pdf");
                    }
                

                // Dùng lại key CŨ từ database để giữ đồng bộ
                byte[] contentToSave;

                if (existingFile.IsEncryptedFile)
                {
                    if (string.IsNullOrEmpty(existingFile.EncryptedKey))
                        return Result<string>.Failure("File encryption key not found.");

                    // Encrypt file đã convert
                    var keyBytes = _encryptService.StringToKey(existingFile.EncryptedKey);
                    var encryptedBase64 = _encryptService.EncryptToBase64(convertedFileBytes.Data, keyBytes);
                    contentToSave = Encoding.UTF8.GetBytes(encryptedBase64);
                }
                else
                {
                    // Không mã hóa
                    contentToSave = convertedFileBytes.Data;
                }

                // Cập nhật file vào Azure Blob và database (bao gồm tên file mới)
                var updateFile = await _fileService.UpdateEncryptedBlobFileByIdAsync(fileId, contentToSave, newFileName);
                if (updateFile.IsSuccess == false)
                {
                    return Result<string>.Failure($"Error when update file: {updateFile.Error}");
                }

                Console.WriteLine($"[DEBUG] File updated successfully in Azure Blob with new name: {newFileName}");

                // Cập nhật trạng thái trong database
                var documentStore = await _unitOfWork.SignDocumentRepository.GetQuery(d => d.SingNowDocumentId == signNowDocumentID).FirstOrDefaultAsync();
                if(documentStore == null)
                {
                    return Result<string>.Failure($"Document not found in database:");
                }
                
                documentStore.Status = "Đã ký";
                documentStore.ModifiedDate = DateTime.Now;
                _unitOfWork.SignDocumentRepository.Update(documentStore);
                
                existingFile.ModifiedDate = DateTime.UtcNow;
                existingFile.EncryptedFileName = newFileName;
                _unitOfWork.FileUploadRepository.Update(existingFile);
                
                // Update status document
                await _documentStatusManager.UpdateStatusDocument(documentSignNow.DocumentId, DocumentStatus.Signed);
                await _unitOfWork.SaveChangesAsync();
                
                return Result<string>.Success($"Upload file successful: File converted to PDF and updated in system");
            }
            catch(Exception ex)
            {
                return Result<string>.Failure($"Error when download document: {ex.Message}");
            }
        }
        public async Task<Result<bool>> CheckExistSignature(string signNowDocumentId, int createdBy)
        {
            try
            {
                var signatureResult = await GetSignatureDocumentSignNow(signNowDocumentId, createdBy);
                if (!signatureResult.IsSuccess)
                    return Result<bool>.Failure(signatureResult.Errors);

                var signatures = signatureResult.Data;

                bool hasSignature =
                    signatures.ValueKind == JsonValueKind.Array &&
                    signatures.GetArrayLength() > 0;

                return Result<bool>.Success(hasSignature);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Error when checking signature existence: {ex.Message}");
            }
        }
       
        public async Task<Result<SignDocument>> GetSignDocumentInDatabase(string documentSignNowId)
        {
            try
            {
                var document = await _unitOfWork.SignDocumentRepository.GetQuery(d => d.SingNowDocumentId == documentSignNowId).FirstOrDefaultAsync();
                if(document == null)
                {
                   return Result<SignDocument>.Failure("Document not found in database");
                }
                return Result<SignDocument>.Success(document);
            }
            catch(Exception ex)
            {
                return Result<SignDocument>.Failure($"Error when get sign document in database: {ex.Message}");
            }
        }
        public async Task<Result<string>> CheckSignatureAndDownloadAsync(string signNowDocumentId,int createdBy)
        {
            try
            {
                // Kiểm tra tồn tại trong DB
                var docResult = await GetSignDocumentInDatabase(signNowDocumentId);
                if (!docResult.IsSuccess)
                    return Result<string>.Failure(docResult.Error);

                var document = docResult.Data;
                if (document.FileId == null)
                    return Result<string>.Failure("Document does not have fileId");

                // Kiểm tra chữ ký
                var signatureCheck = await CheckExistSignature(signNowDocumentId,createdBy);
                if (!signatureCheck.IsSuccess)
                    return Result<string>.Failure(signatureCheck.Error);

                if (!signatureCheck.Data)
                    return Result<string>.Failure("Document has not been signed yet");

                // Đã ký → tải về và cập nhật file
                var downloadResult = await DownloadDocumentFromSignNow(signNowDocumentId, document.FileId.Value, createdBy);
                if (!downloadResult.IsSuccess)
                {
                    return Result<string>.Failure($"Update failed: {downloadResult.Error}");
                }
                return Result<string>.Success("Update success");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Error in check and download: {ex.Message}");
            }
        }

       

        /// <summary>
        /// Convert file sang PDF nếu cần thiết trước khi upload vào hệ thống
        /// </summary>
        private async Task<Result<byte[]>> ConvertToPdfIfNeededAsync(byte[] fileBytes, FileUpload existingFile)
        {
            try
            {
                // Lấy tên file gốc
                string originalFileName = "signed-document";
                if (!string.IsNullOrEmpty(existingFile.EncryptedFileName))
                {
                    try
                    {
                        var originalKey = _encryptService.StringToKey(existingFile.EncryptedKey);
                        var fileNameBytes = _encryptService.DecryptFromBase64(existingFile.EncryptedFileName, originalKey);
                        originalFileName = Encoding.UTF8.GetString(fileNameBytes);
                    }
                    catch
                    {
                        originalFileName = "signed-document";
                    }
                }

                // Kiểm tra xem có cần convert sang PDF không
                if (!_documentConversionService.NeedsConversion(originalFileName))
                {
                    // Không cần convert, trả về file gốc
                    return Result<byte[]>.Success(fileBytes);
                }

                // Lấy content type từ extension
                var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
                string contentType = extension switch
                {
                    ".doc" => "application/msword",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    _ => "application/octet-stream"
                };

                // Convert sang PDF
                var conversionResult = await _documentConversionService.ConvertToPdfAsync(fileBytes, originalFileName, contentType);
                if (!conversionResult.IsSuccess)
                {
                    return Result<byte[]>.Failure($"Failed to convert {originalFileName} to PDF: {conversionResult.Error}");
                }

                return Result<byte[]>.Success(conversionResult.Data);
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure($"Error in ConvertToPdfIfNeededAsync: {ex.Message}");
            }
        }

   

      

        public Task<Result<bool>> ConnectiveToSignNow(SingNowConnectiveModel signNowAccount, int createdBy)
        {
            try
            {
                var user = _unitOfWork.AppUserRepository.GetQuery(u => u.Id == createdBy).Include(u => u.Organization).FirstOrDefaultAsync();
                var organization = user.Result.Organization.Id;

                var account = new SignNowAccount
                {

                    UserName = signNowAccount.UserName,
                    Password = signNowAccount.Password,
                    OrganizationId = organization,
                    AuthorizationCode = signNowAccount.AuthorizationCode,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = createdBy,

                };
                _unitOfWork.SignNowAccountRepository.Add(account);
                _unitOfWork.SaveChangesAsync();
                return Task.FromResult(Result<bool>.Success(true));
            }
            catch (Exception ex)
            {
                return Task.FromResult(Result<bool>.Failure($"Error when connect to SignNow: {ex.Message}"));
            }
        }

        /// <summary>
        /// Lấy tên người ký từ bảng SignDocument theo DocumentId
        /// </summary>
        /// <param name="documentId">ID của document</param>
        /// <returns>Tên người ký</returns>
        public async Task<Result<string>> GetSignerNameByDocumentIdAsync(int documentId)
        {
            try
            {
                var signDocument = await _unitOfWork.SignDocumentRepository
                    .GetQuery()
                    .Where(sd => sd.DocumentId == documentId && !sd.IsDeleted)
                    .Include(sd => sd.User)
                    .FirstOrDefaultAsync();

                if (signDocument == null)
                {
                    return Result<string>.Failure("Không tìm thấy thông tin ký cho document này.");
                }

                if (signDocument.User == null)
                {
                    return Result<string>.Failure("Không tìm thấy thông tin người ký.");
                }

                var signerName = $"{signDocument.User.FirstName} {signDocument.User.LastName}".Trim();
                return Result<string>.Success(signerName);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Lỗi khi lấy tên người ký: {ex.Message}");
            }
        }
    }
}
