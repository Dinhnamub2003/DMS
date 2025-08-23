using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Microsoft.Extensions.Configuration;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Model.Model.StamModel;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.EncryptManager;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.FileUploadManager
{
    public class StampFileService : IStampFileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptService _encryptService;
        private readonly BlobContainerClient _containerClient;
        private readonly IDocumentStatusManager _documentStatusManager;

        public StampFileService(IConfiguration configuration, IUnitOfWork uow, IEncryptService encryptService, IDocumentStatusManager documentStatusManager)
        {
            _unitOfWork = uow;
            _encryptService = encryptService;
            _documentStatusManager = documentStatusManager;

            var conn = configuration["AzureBlob:ConnectionString"]
                       ?? throw new InvalidOperationException("AzureBlob:ConnectionString not configured");
            var container = configuration["AzureBlob:Container"]
                            ?? throw new InvalidOperationException("AzureBlob:Container not configured");
            _containerClient = new BlobContainerClient(conn, container);
            _containerClient.CreateIfNotExists();
        }

        public async Task<Result<bool>> StampTextAndOverwriteAsync(StampRequest req)
        {
            try
            {
                var file = await _unitOfWork.FileUploadRepository.GetByIdAsync(req.FileId);
                if (file == null) return Result<bool>.Failure("File not found.");

                // Truy vấn document từ FileId để lấy DocumentId
                var document = await _unitOfWork.DocumentRepository.GetByIdAsync(file.DocumentId);
                if (document == null) return Result<bool>.Failure("Document not found.");

                // 1) Tải và giải mã bytes PDF gốc
                var encSvc = _encryptService as EncryptionService
                             ?? throw new InvalidOperationException("Encrypt service mismatch");
                var (originalBytes, contentType, originalName) = await DownloadDecryptedFileAsync(file, encSvc);
                if (!string.Equals(contentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
                    return Result<bool>.Failure("Only PDF is supported.");

                // 2) Stamp chữ (cố gắng dùng font Unicode mặc định nếu không truyền vào)
                var defaultFont = TryLoadDefaultUnicodeFont();
                var stampedBytes = StampPdfText(originalBytes, req.Stamps, defaultFont);

                // 3) Mã hóa lại nếu file gốc mã hóa
                byte[] toStore;
                if (file.IsEncryptedFile)
                {
                    var key = encSvc.StringToKey(file.EncryptedKey);
                    var encryptedBase64 = encSvc.EncryptToBase64(stampedBytes, key);
                    toStore = Encoding.UTF8.GetBytes(encryptedBase64);
                }
                else
                {
                    toStore = stampedBytes;
                }

                // 4) Ghi đè blob hiện tại
                var blobClient = _containerClient.GetBlobClient(file.Path);
                using (var ms = new System.IO.MemoryStream(toStore))
                {
                    await blobClient.UploadAsync(ms, overwrite: true);
                    var headers = new BlobHttpHeaders
                    {
                        ContentType = file.IsEncryptedFile ? "application/octet-stream" : "application/pdf"
                    };
                    await blobClient.SetHttpHeadersAsync(headers);
                }

                // 5) Cập nhật kích thước file
                file.FileSize = toStore.LongLength;
                _unitOfWork.FileUploadRepository.Update(file);

                await _documentStatusManager.UpdateStatusDocument((int)document.Id, DocumentStatus.AddSymbolNumber);

                // 7) Lưu tất cả thay đổi
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Stamp error: {ex.Message}");
            }
        }

        // Tải + giải mã (bóc từ FileService của bạn)
        private async Task<(byte[] content, string contentType, string fileName)>
          DownloadDecryptedFileAsync(FileUpload file, EncryptionService encryptionService)
        {
            var encryptedBytes = await DownloadEncryptedFileAsync(file.Path);
            byte[] originalBytes;
            string fileName;
            if (file.IsEncryptedFile)
            {
                var keyBytes = encryptionService.StringToKey(file.EncryptedKey);
                var encryptedBase64 = Encoding.UTF8.GetString(encryptedBytes);
                originalBytes = encryptionService.DecryptFromBase64(encryptedBase64, keyBytes);

                string fileNameLocal;
                if (!string.IsNullOrEmpty(file.EncryptedFileName))
                {
                    try
                    {
                        var fileNameBytes = encryptionService.DecryptFromBase64(file.EncryptedFileName, keyBytes);
                        fileNameLocal = Encoding.UTF8.GetString(fileNameBytes);
                    }
                    catch { fileNameLocal = "error-decoding-name.pdf"; }
                }
                else
                {
                    fileNameLocal = "unknown.pdf";
                }
                fileName = fileNameLocal;
            }
            else
            {
                originalBytes = encryptedBytes;
                fileName = file.EncryptedFileName ?? "unknown.pdf";
            }

            string contentType = "application/pdf";
            return (originalBytes, contentType, fileName);
        }

        private async Task<byte[]> DownloadEncryptedFileAsync(string blobName)
        {
            var blobClient = _containerClient.GetBlobClient(blobName);
            if (!await blobClient.ExistsAsync()) throw new FileNotFoundException($"Blob '{blobName}' not found.");
            using var ms = new MemoryStream();
            await blobClient.DownloadToAsync(ms);
            return ms.ToArray();
        }

        // Logic viết chữ lên PDF bằng iText 7
        private static byte[] StampPdfText(byte[] pdfBytes, IEnumerable<TextStampDto> stamps, byte[]? fontTtf = null)
        {
            using var input = new MemoryStream(pdfBytes);
            using var output = new MemoryStream();
            using var pdf = new PdfDocument(new PdfReader(input), new PdfWriter(output));

            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            if (fontTtf != null)
            {
                string tempFontPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".ttf");
                try
                {
                    System.IO.File.WriteAllBytes(tempFontPath, fontTtf);
                    font = PdfFontFactory.CreateFont(tempFontPath, PdfEncodings.IDENTITY_H);
                }
                finally
                {
                    try { System.IO.File.Delete(tempFontPath); } catch { }
                }
            }

            foreach (var s in stamps)
            {
                var pageIndex = Math.Max(1, s.Page);
                if (pageIndex > pdf.GetNumberOfPages()) continue;

                var page = pdf.GetPage(pageIndex);
                Rectangle size = page.GetPageSize();
                float pageWidth = size.GetWidth();
                float pageHeight = size.GetHeight();

                float x = (float)(s.XPercent * pageWidth);
                float yFromTop = (float)(s.YPercent * pageHeight);
                float y = pageHeight - yFromTop;

                var canvas = new PdfCanvas(page);
                canvas.BeginText();
                canvas.SetFontAndSize(font, s.FontSize <= 0 ? 12 : s.FontSize);

                // Màu chữ
                Color color = ColorConstants.BLACK;
                try
                {
                    if (!string.IsNullOrWhiteSpace(s.Color) && s.Color.StartsWith("#") && s.Color.Length == 7)
                    {
                        var r = Convert.ToInt32(s.Color.Substring(1, 2), 16);
                        var g = Convert.ToInt32(s.Color.Substring(3, 2), 16);
                        var b = Convert.ToInt32(s.Color.Substring(5, 2), 16);
                        color = new DeviceRgb(r, g, b);
                    }
                }
                catch { /* ignore */ }
                canvas.SetFillColor(color);

                canvas.MoveText(x, y);
                canvas.ShowText(s.Text ?? "");
                canvas.EndText();
                canvas.Release();
            }

            pdf.Close();
            return output.ToArray();
        }

        // Tìm một font Unicode mặc định (ưu tiên Windows: Segoe UI, Arial; Linux: DejaVuSans)
        private static byte[]? TryLoadDefaultUnicodeFont()
        {
            try
            {
                // Windows paths
                var winDir = Environment.GetEnvironmentVariable("WINDIR");
                if (!string.IsNullOrEmpty(winDir))
                {
                    string[] candidates = new[]
                    {
                        System.IO.Path.Combine(winDir, "Fonts", "segoeui.ttf"),
                        System.IO.Path.Combine(winDir, "Fonts", "arial.ttf"),
                        System.IO.Path.Combine(winDir, "Fonts", "tahoma.ttf")
                    };
                    foreach (var p in candidates)
                    {
                        if (System.IO.File.Exists(p))
                        {
                            return System.IO.File.ReadAllBytes(p);
                        }
                    }
                }

                // Linux common path
                string[] linuxCandidates = new[]
                {
                    "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
                };
                foreach (var p in linuxCandidates)
                {
                    if (System.IO.File.Exists(p))
                    {
                        return System.IO.File.ReadAllBytes(p);
                    }
                }
            }
            catch
            {
                // ignore and fallback
            }
            return null;
        }
    }
}
