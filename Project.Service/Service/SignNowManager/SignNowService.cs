using Microsoft.EntityFrameworkCore;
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
                    return Result<string>.Failure($"Upload failed: {response.StatusCode} - {responseBody}");

                var json = JsonDocument.Parse(responseBody);
                var signNowDocId = json.RootElement.GetProperty("id").GetString();

                var signNowDocument = new SignDocument
                {
                    DocumentId = documentId,
                    SingNowDocumentId = signNowDocId,
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.UtcNow,
                    Status = "Chưa ký",
                    isCompleted = false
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

        public async Task<Result<SignDocument>> GetDocumentSignNow(int documentId)
        {
            try
            {
                var documentSign = await _unitOfWork.SignDocumentRepository
                    .GetQuery()
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);

                return documentSign == null
                    ? Result<SignDocument>.Failure("Document sign not found")
                    : Result<SignDocument>.Success(documentSign);
            }
            catch (Exception ex)
            {
                return Result<SignDocument>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<Result<SignNowEmbeddedLinkModel>> GetEmbeddedLinkAsync(int documentId, int userId)
        {
            try
            {
                var tokenResult = await GetAccessToken();
                if (!tokenResult.IsSuccess)
                    return Result<SignNowEmbeddedLinkModel>.Failure($"Error when get access token: {tokenResult.Errors}");

                var accessToken = tokenResult.Data;

                var documentSign = await _unitOfWork.SignDocumentRepository.GetQuery()
                    .Where(d => d.DocumentId == documentId)
                    .FirstOrDefaultAsync();

                if (documentSign == null)
                    return Result<SignNowEmbeddedLinkModel>.Failure("Document sign not found");

                var signNowDocId = documentSign.SingNowDocumentId;

                var requestBody = new
                {
                    redirect_uri,
                    link_expiration = 30
                };

                var requestMessage = new HttpRequestMessage(HttpMethod.Post,
                    $"{_baseUrl}/v2/documents/{signNowDocId}/embedded-editor");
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

    }
}
