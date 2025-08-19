using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Project.Shared.Common;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Project.Service.Service.SignNowManager
{
    public class DocumentConversionService : IDocumentConversionService
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".doc", ".docx"
        };

        public bool NeedsConversion(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                Console.WriteLine($"[DEBUG] NeedsConversion: fileName is null or empty");
                return false;
            }

            var extension = Path.GetExtension(fileName);
            var isPdf = string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase);
            var isSupported = SupportedExtensions.Contains(extension);
            
            Console.WriteLine($"[DEBUG] NeedsConversion: fileName={fileName}, extension={extension}, isPdf={isPdf}, isSupported={isSupported}");
            
            return !isPdf && isSupported;
        }

        public IEnumerable<string> GetSupportedFormats()
        {
            return SupportedExtensions;
        }

        public async Task<Result<byte[]>> ConvertToPdfAsync(byte[] fileBytes, string fileName, string contentType)
        {
            try
            {
                var extension = Path.GetExtension(fileName).ToLowerInvariant();
                Console.WriteLine($"[DEBUG] Converting file: {fileName}, Extension: {extension}");
                
                switch (extension)
                {
                    case ".doc":
                    case ".docx":
                        Console.WriteLine($"[DEBUG] Word document detected, starting conversion...");
                        return await ConvertWordToPdfAsync(fileBytes, extension);
                    
                    default:
                        // Nếu không phải Word document, trả về file gốc
                        Console.WriteLine($"[DEBUG] Not a Word document, returning original file");
                        return Result<byte[]>.Success(fileBytes);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Error in ConvertToPdfAsync: {ex.Message}");
                return Result<byte[]>.Failure($"Error converting file to PDF: {ex.Message}");
            }
        }

        private async Task<Result<byte[]>> ConvertWordToPdfAsync(byte[] fileBytes, string extension)
        {
            try
            {
                Console.WriteLine($"[DEBUG] Starting Word to PDF conversion for {extension} file");
                
                // Sử dụng OpenXML để đọc nội dung Word
                using var stream = new MemoryStream(fileBytes);
                using var document = WordprocessingDocument.Open(stream, false);
                
                var body = document.MainDocumentPart?.Document?.Body;
                if (body == null)
                {
                    Console.WriteLine($"[DEBUG] Invalid Word document structure - body is null");
                    return Result<byte[]>.Failure("Invalid Word document structure");
                }

                Console.WriteLine($"[DEBUG] Word document structure valid, extracting content...");

                // Tạo HTML content từ Word document
                var htmlContent = ConvertWordToHtml(body);
                Console.WriteLine($"[DEBUG] HTML content extracted, length: {htmlContent.Length}");
                
                // Convert HTML sang PDF
                var pdfBytes = CreateSimplePdfFromText(htmlContent);
                Console.WriteLine($"[DEBUG] PDF created successfully, size: {pdfBytes.Length}");
                
                return Result<byte[]>.Success(pdfBytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Error in ConvertWordToPdfAsync: {ex.Message}");
                return Result<byte[]>.Failure($"Error converting Word to PDF: {ex.Message}");
            }
        }

        private string ConvertWordToHtml(Body body)
        {
            var html = new System.Text.StringBuilder();
            html.AppendLine("<html><body>");
            
            foreach (var element in body.Elements())
            {
                if (element is Paragraph paragraph)
                {
                    html.AppendLine("<p>");
                    foreach (var run in paragraph.Elements())
                    {
                        if (run is Run textRun)
                        {
                            html.Append(textRun.InnerText);
                        }
                    }
                    html.AppendLine("</p>");
                }
            }
            
            html.AppendLine("</body></html>");
            return html.ToString();
        }

        private byte[] CreateSimplePdfFromText(string htmlContent)
        {
            // Tạo PDF đơn giản từ text/HTML
            // Vì project chưa có iTextSharp, tôi sẽ tạo một PDF cơ bản
            // Trong thực tế, bạn nên cài đặt iTextSharp hoặc tương tự để tạo PDF đẹp hơn
            
            var textContent = System.Text.RegularExpressions.Regex.Replace(htmlContent, "<[^>]*>", "");
            
            // Giới hạn độ dài text để tránh PDF quá lớn
            if (textContent.Length > 1000)
            {
                textContent = textContent.Substring(0, 1000) + "...";
            }
            
            // Tạo PDF đơn giản với nội dung text
            // Đây là placeholder - trong thực tế cần dùng library như iTextSharp
            var pdfContent = $"%PDF-1.4\n1 0 obj\n<<\n/Type /Catalog\n/Pages 2 0 R\n>>\nendobj\n2 0 obj\n<<\n/Type /Pages\n/Kids [3 0 R]\n/Count 1\n>>\nendobj\n3 0 obj\n<<\n/Type /Page\n/Parent 2 0 R\n/MediaBox [0 0 612 792]\n/Contents 4 0 R\n>>\nendobj\n4 0 obj\n<<\n/Length {textContent.Length}\n>>\nstream\nBT\n/F1 12 Tf\n72 720 Td\n({textContent}) Tj\nET\nendstream\nendobj\nxref\n0 5\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000204 00000 n \ntrailer\n<<\n/Size 5\n/Root 1 0 R\n>>\nstartxref\n{textContent.Length + 300}\n%%EOF";
            
            return System.Text.Encoding.UTF8.GetBytes(pdfContent);
        }
    }
}
