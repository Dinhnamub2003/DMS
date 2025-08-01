using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Configuration;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.SignDocumentModel;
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

        private readonly string _baseUrl;
        private readonly string _username;
        private readonly string _password;
        private readonly string _basicAuthToken;
        private readonly string redirect_uri;

        private DateTime _accessTokenExpiration;
        private string _accessToken;

        public SignNowService(
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IFileService fileService,
            IEncryptService encryptService)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
            _fileService = fileService;
            _encryptService = encryptService;

            var signNowConfig = configuration.GetSection("SignNow");
            _baseUrl = signNowConfig["BaseUrl"];
            _username = signNowConfig["Username"];
            _password = signNowConfig["Password"];
            _basicAuthToken = signNowConfig["BasicAuthToken"];
            redirect_uri = signNowConfig["RedirectUri"];

            if (string.IsNullOrEmpty(_baseUrl) || string.IsNullOrEmpty(_username) ||
                string.IsNullOrEmpty(_password) || string.IsNullOrEmpty(_basicAuthToken))
            {
                throw new ArgumentException("SignNow configuration is not properly set in appsettings.json");
            }
        }

        public async Task<Result<string>> GetAccessToken()
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _accessTokenExpiration)
                return Result<string>.Success(_accessToken);

            try
            {
                var tokenUrl = $"{_baseUrl}/oauth2/token";
                var formData = new List<KeyValuePair<string, string>>
                {
                    new("username", _username),
                    new("password", _password),
                    new("grant_type", "password"),
                    new("scope", "*")
                };

                var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
                {
                    Content = new FormUrlEncodedContent(formData)
                };

                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _basicAuthToken);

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
                var tokenResult = await GetAccessToken();
                if (!tokenResult.IsSuccess)
                    return Result<string>.Failure(tokenResult.Errors);

                var accessToken = tokenResult.Data;

                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (file == null)
                    return Result<string>.Failure("File not found");

                var (fileBytes, contentType, fileName) =
                    await _fileService.DownloadDecryptedFileAsync(file, (EncryptionService)_encryptService);

                // Validation để debug
                if (fileBytes == null || fileBytes.Length == 0)
                    return Result<string>.Failure("File content is empty after decryption");

                if (string.IsNullOrEmpty(fileName))
                    return Result<string>.Failure("File name is empty after decryption");

                // Log thông tin file để debug
                Console.WriteLine($"Upload file to SignNow - FileName: {fileName}, Size: {fileBytes.Length}, ContentType: {contentType}");

                // Kiểm tra file format để đảm bảo tính hợp lệ
                var fileExtension = Path.GetExtension(fileName).ToLower();
                
                if (fileExtension == ".pdf" && fileBytes.Length >= 4)
                {
                    // PDF file nên bắt đầu với %PDF
                    var pdfHeader = Encoding.ASCII.GetString(fileBytes.Take(4).ToArray());
                    if (pdfHeader != "%PDF")
                    {
                        Console.WriteLine($"Warning: PDF file doesn't have valid header. Header: {pdfHeader}");
                        // Chuyển contentType thành application/octet-stream để thử
                        contentType = "application/octet-stream";
                    }
                }
                else if (fileExtension == ".docx" && fileBytes.Length >= 4)
                {
                    // DOCX là ZIP file, nên bắt đầu với PK
                    var docxHeader = Encoding.ASCII.GetString(fileBytes.Take(2).ToArray());
                    if (docxHeader != "PK")
                    {
                        Console.WriteLine($"Warning: DOCX file doesn't have valid header. Header: {docxHeader}");
                        contentType = "application/octet-stream";
                    }
                }
                
                // Đảm bảo filename không có ký tự đặc biệt
                fileName = Path.GetFileName(fileName); // Remove any path info
                fileName = fileName.Replace(" ", "_"); // Replace spaces

                using var content = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                content.Add(fileContent, "file", fileName);

                var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/document");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"First upload attempt failed: {response.StatusCode} - {responseBody}");
                    
                    // Backup approach: Force PDF format
                    if (!fileName.ToLower().EndsWith(".pdf"))
                    {
                        Console.WriteLine("Trying backup approach with PDF format...");
                        
                        fileName = Path.ChangeExtension(fileName, ".pdf");
                        contentType = "application/pdf";
                        
                        using var retryContent = new MultipartFormDataContent();
                        var retryFileContent = new ByteArrayContent(fileBytes);
                        retryFileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                        retryContent.Add(retryFileContent, "file", fileName);

                        var retryRequest = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/document");
                        retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                        retryRequest.Content = retryContent;
                        
                        var retryResponse = await _httpClient.SendAsync(retryRequest);
                        var retryResponseBody = await retryResponse.Content.ReadAsStringAsync();
                        
                        if (!retryResponse.IsSuccessStatusCode)
                        {
                            return Result<string>.Failure($"Upload failed even with backup approach: {retryResponse.StatusCode} - {retryResponseBody}");
                        }
                        
                        response = retryResponse;
                        responseBody = retryResponseBody;
                        Console.WriteLine("Backup approach succeeded!");
                    }
                    else
                    {
                        return Result<string>.Failure($"Upload failed: {response.StatusCode} - {responseBody}");
                    }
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

        public async Task<Result<JsonElement>> GetSignatureDocumentSignNow(string documentSignId)
        {
            try
            {
                var tokenResult = await GetAccessToken();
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




        public async Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(string documentSignNowId, int userId)
        {
            try
            {
                var tokenResult = await GetAccessToken();
                if (!tokenResult.IsSuccess)
                    return Result<SignNowEmbeddedLinkModel>.Failure($"Error when get access token: {tokenResult.Errors}");

                var accessToken = tokenResult.Data;

                //var documentSign = await _unitOfWork.SignDocumentRepository.GetQuery()
                //    .Where(d => d.DocumentId == documentId)
                //    .FirstOrDefaultAsync();

                //if (documentSign == null)
                //    return Result<SignNowEmbeddedLinkModel>.Failure("Document sign not found");

                //var signNowDocId = documentSign.SingNowDocumentId;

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
                //// Create even webhook
                //var webhookResult = await CreateWebhookAsync(signNowDocId);
                //if (!webhookResult.IsSuccess)
                //{
                //    return Result<SignNowEmbeddedLinkModel>.Failure($"Link created but webhook failed: {webhookResult.Error}");
                //}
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

        public async Task<Result<string>> DownloadDocumentFromSignNow(string signNowDocumentID, int fileId)
        {
            try
            {
                //Get access token
                var tokenResult = await GetAccessToken();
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

                //Get existing file 
                var existingFile = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (existingFile == null)
                    return Result<string>.Failure("File not found.");

                if (string.IsNullOrEmpty(existingFile.EncryptedKey))
                    return Result<string>.Failure("File encryption key not found.");

                // Dùng lại key CŨ từ database để giữ đồng bộ
                var keyBytes = _encryptService.StringToKey(existingFile.EncryptedKey);
                var encryptedBase64 = _encryptService.EncryptToBase64(fileBytes, keyBytes);
                var encryptedBytes = Encoding.UTF8.GetBytes(encryptedBase64);

               
                // Check exist signature
                var existSignature = await GetSignatureDocumentSignNow(signNowDocumentID);
                if (existSignature.IsSuccess)
                {
                    //Try update
                    var updateFile = await _fileService.UpdateEncryptedBlobFileByIdAsync(fileId, encryptedBytes);
                    if (updateFile.IsSuccess == false)
                    {
                        return Result<string>.Failure($"Error when update file: {updateFile.Error}");
                    }
                    var documentStore = await _unitOfWork.SignDocumentRepository.GetQuery(d => d.SingNowDocumentId == signNowDocumentID).FirstOrDefaultAsync();
                    if(documentStore == null)
                    {
                        return Result<string>.Failure($"Document not found in database:");
                    }
                    documentStore.Status = "Đã ký";
                    documentStore.ModifiedDate = DateTime.Now;
                    _unitOfWork.SignDocumentRepository.Update(documentStore);
                    existingFile.ModifiedDate = DateTime.UtcNow;
                    _unitOfWork.FileUploadRepository.Update(existingFile);
                    
                    await _unitOfWork.SaveChangesAsync();
                }
                
                return Result<string>.Success($"Upload file successful:");
            }
            catch(Exception ex)
            {
                return Result<string>.Failure($"Error when download document: {ex.Message}");
            }
        }
        public async Task<Result<bool>> CheckExistSignature(string signNowDocumentId)
        {
            try
            {
                var signatureResult = await GetSignatureDocumentSignNow(signNowDocumentId);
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
        public async Task<Result<bool>> CreateWebhookAsync(string signNowDocumentId)
        {
            try
            {
                var tokenResult = await GetAccessToken();
                if (!tokenResult.IsSuccess)
                    return Result<bool>.Failure(tokenResult.Errors);

                var accessToken = tokenResult.Data;

                var requestBody = new
                {
                    @event = "document.complete",
                    entity_id = signNowDocumentId,
                    action = "callback",
                    attributes = new
                    {
                        callback = "http://example.com/",
                        use_tls_12 = true,
                        docid_queryparam = true,
                        headers = new
                        {
                            string_head = "test",
                            int_head = 12,
                            bool_head = false,
                            float_head = 12.24
                        },
                        include_metadata = true
                    }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/v2/event-subscriptions");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return Result<bool>.Failure($"Failed to create webhook: {response.StatusCode} - {content}");

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Exception during webhook creation: {ex.Message}");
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
        public async Task<Result<string>> CheckSignatureAndDownloadAsync(string signNowDocumentId)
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
                var signatureCheck = await CheckExistSignature(signNowDocumentId);
                if (!signatureCheck.IsSuccess)
                    return Result<string>.Failure(signatureCheck.Error);

                if (!signatureCheck.Data)
                    return Result<string>.Failure("Document has not been signed yet");

                // Đã ký → tải về và cập nhật file
                var downloadResult = await DownloadDocumentFromSignNow(signNowDocumentId, document.FileId.Value);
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

        public async Task<Result<(byte[] encryptedContent, string fileName)>> DownloadEncryptedDocumentFromSignNow(string signNowDocumentID, int fileId)
        {
            try
            {
                // Get access token
                var tokenResult = await GetAccessToken();
                if (!tokenResult.IsSuccess)
                    return Result<(byte[], string)>.Failure($"Error when get access token: {tokenResult.Errors}");

                var accessToken = tokenResult.Data;
                
                // Get existing file for metadata
                var existingFile = await _unitOfWork.FileUploadRepository.GetByIdAsync(fileId);
                if (existingFile == null)
                    return Result<(byte[], string)>.Failure("File not found.");

                // Download from SignNow
                var requestUrl = $"{_baseUrl}/document/{signNowDocumentID}/download?type=collapsed";
                var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result<(byte[], string)>.Failure($"Failed to download document from SignNow. Status: {response.StatusCode}, Content: {errorContent}");
                }

                // Get response
                var fileBytes = await response.Content.ReadAsByteArrayAsync();

                // Encrypt file to base64 (để nhất quán với cách lưu ban đầu)
                var key = _encryptService.GenerateKey();
                var encryptedBase64 = _encryptService.EncryptToBase64(fileBytes, key);
                var encryptedBytes = Encoding.UTF8.GetBytes(encryptedBase64);

                // Giải mã tên file gốc để có metadata
                string fileName = "signed-document.pdf.enc";
                if (!string.IsNullOrEmpty(existingFile.EncryptedFileName))
                {
                    try
                    {
                        var originalKey = _encryptService.StringToKey(existingFile.EncryptedKey);
                        var fileNameBytes = _encryptService.DecryptFromBase64(existingFile.EncryptedFileName, originalKey);
                        var originalFileName = Encoding.UTF8.GetString(fileNameBytes);
                        fileName = $"signed_{originalFileName}.enc";
                    }
                    catch
                    {
                        fileName = "signed-document.enc";
                    }
                }

                return Result<(byte[], string)>.Success((encryptedBytes, fileName));
            }
            catch (Exception ex)
            {
                return Result<(byte[], string)>.Failure($"Error when download encrypted document: {ex.Message}");
            }
        }



    }
}
