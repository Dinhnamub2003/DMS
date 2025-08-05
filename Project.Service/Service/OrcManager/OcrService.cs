using ImageMagick;
using Project.Model.Model.DocumentModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Tesseract;

namespace Project.Service.Service.OrcManager
{
    public class OcrService
    {
        private readonly string _tessdataPath = Path.Combine(AppContext.BaseDirectory, "Tools", "Tesseract", "tessdata");

        private static readonly HashSet<string> SupportedImageExtensions = new()
        {
            ".png", ".jpg", ".jpeg", ".bmp", ".tiff"
        };

        public bool IsSupportedFileExtension(string ext)
        {
            ext = ext.ToLowerInvariant();
            return ext == ".pdf" || SupportedImageExtensions.Contains(ext);
        }

        public async Task<string> ExtractHeaderTextAsync(string filePath, int maxPages = 1, int maxLines = 50)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            var sb = new StringBuilder();

            if (ext == ".pdf")
            {
                var images = ConvertPdfToImages(filePath);
                var selectedImages = images.Take(maxPages);

                foreach (var imgPath in selectedImages)
                {
                    var text = ExtractText(imgPath);
                    sb.AppendLine(text);
                    File.Delete(imgPath); // cleanup
                }
            }
            else if (SupportedImageExtensions.Contains(ext))
            {
                var fullText = ExtractText(filePath);
                var lines = fullText.Split('\n')
                                    .Where(l => !string.IsNullOrWhiteSpace(l))
                                    .Take(maxLines);
                sb.AppendLine(string.Join("\n", lines));
            }
            else
            {
                throw new InvalidOperationException("Unsupported file type for OCR.");
            }

            return sb.ToString();
        }
        public async Task<string> ScanFullTextAsync(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            var sb = new StringBuilder();

            if (ext == ".pdf")
            {
                var images = ConvertPdfToImages(filePath); // Convert tất cả các trang PDF
                foreach (var imgPath in images)
                {
                    var text = ExtractText(imgPath);
                    sb.AppendLine(text);
                    File.Delete(imgPath); // cleanup ảnh tạm

                    // Ngắt sớm nếu đủ giới hạn
                    if (sb.Length > 3000)
                        break;
                }
            }
            else if (SupportedImageExtensions.Contains(ext))
            {
                var text = ExtractText(filePath);
                sb.AppendLine(text);
            }
            else
            {
                throw new InvalidOperationException("Unsupported file type for OCR.");
            }

            // Giới hạn nội dung trả về
            var fullText = sb.ToString();
            return fullText.Length <= 7000 ? fullText : fullText.Substring(0, 7000);
        }


        public string ExtractText(string imagePath)
        {
            using var engine = new TesseractEngine(_tessdataPath, "vie", EngineMode.Default);
            using var img = Pix.LoadFromFile(imagePath);
            using var page = engine.Process(img);
            return page.GetText();
        }

        public List<string> ConvertPdfToImages(string pdfPath)
        {
            var outputImages = new List<string>();
            using var images = new MagickImageCollection();
            var settings = new MagickReadSettings { Density = new Density(300, 300) };

            images.Read(pdfPath, settings);

            int index = 0;
            foreach (var image in images)
            {
                image.Format = MagickFormat.Png;
                var imgPath = Path.Combine(Path.GetTempPath(), $"page_{index++}_{Path.GetFileNameWithoutExtension(pdfPath)}.png");
                image.Write(imgPath);
                outputImages.Add(imgPath);
            }

            return outputImages;
        }

        public MetadataResultModel ParseMetadata(string rawText)
        {
            var result = new MetadataResultModel();

            var lines = rawText.Split('\n')
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            // ===== Cơ quan ban hành =====
            for (int i = 0; i < Math.Min(lines.Count - 2, 10); i++)
            {
                string combined = lines[i] + " " + lines[i + 1];

                if (Regex.IsMatch(combined, @"Ủ[YI] BAN|SỞ|BỘ|VIỆN|TRƯỜNG|CÔNG TY", RegexOptions.IgnoreCase))
                {
                    result.Organization = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(combined.ToLower());
                    break;
                }
            }

            // ===== Số văn bản =====
            var matchSo = Regex.Match(rawText, @"S[ốôơoO0]?\s*[:\-]?\s*(\d{1,5})\s*/\s*([A-Z]+(?:-[A-Z]+)?)", RegexOptions.IgnoreCase);
            if (matchSo.Success)
            {
                result.SymbolNumber = $"{matchSo.Groups[1].Value.Trim()}/{matchSo.Groups[2].Value.Trim()}";
            }

            // ===== Ngày ban hành =====
            var matchNgay = Regex.Match(rawText,
                @"(?:ngày)?\s*(\d{1,2})\s*(?:\/|\-|\s+tháng\s+)?(\d{1,2})\s*(?:\/|\-|\s+năm\s+)?(\d{4})",
                RegexOptions.IgnoreCase);
            if (matchNgay.Success &&
                int.TryParse(matchNgay.Groups[1].Value, out int day) &&
                int.TryParse(matchNgay.Groups[2].Value, out int month) &&
                int.TryParse(matchNgay.Groups[3].Value, out int year))
            {
                try { result.ProcessingEndDate = new DateTime(year, month, day); } catch { }
            }

            // ===== Trích yếu =====
            for (int i = 0; i < lines.Count - 1; i++)
            {
                var matchTrichYeu = Regex.Match(lines[i], @"(V[\/\\]?[vV]|Về việc|về việc)\s*[:\-]?\s*(.+)", RegexOptions.IgnoreCase);
                if (matchTrichYeu.Success)
                {
                    var sb = new StringBuilder(matchTrichYeu.Groups[2].Value.Trim());

                    if (!Regex.IsMatch(lines[i + 1], @"ngày|năm|\d{4}"))
                    {
                        sb.Append(" ").Append(lines[i + 1].Trim());
                    }

                    result.Summary = sb.ToString().Trim();

                    // Xử lý ký tự lỗi OCR
                    result.Summary = Regex.Replace(result.Summary, @"\b([A-Z])(?:\s+\1\b)+", "$1", RegexOptions.IgnoreCase);
                    result.Summary = Regex.Replace(result.Summary, @"(?:\b[A-Z]\b\s*){2,}", "", RegexOptions.IgnoreCase);
                    break;
                }
            }

            return result;
        }
    }
}
