using Microsoft.Extensions.Configuration;
using Project.Model.Model.DocumentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Project.Service.Service.OrcManager
{
    public class GeminiMetadataService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiMetadataService(IConfiguration config)
        {
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
        }

        public async Task<MetadataResultModel> ExtractMetadataAsync(string ocrText)
        {
            // Corrected raw string literal for 'prompt'
            // We use {ocrText} to directly embed the content of the ocrText variable.
            string prompt =
            $"Bạn là hệ thống AI. Hãy phân tích dữ liệu OCR tiếng Việt sau và chỉ trả về JSON đúng định dạng bên dưới, không giải thích, không thêm mô tả, không ghi 'Dưới đây là kết quả' hay bất kỳ chữ nào khác." +
            "{\n" +
            "  \"Organization\": \"Tên cơ quan ban hành\",\n" +
            "  \"SymbolNumber\": \"Số hiệu văn bản\",\n" +
            "  \"ProcessingEndDate\": \"yyyy-MM-dd\",\n" +
            "  \"Summary\": \"Trích yếu chỉ cần lấy trong V/v\"\n" +
            "}\n\n" +
            "Dữ liệu OCR:\n\"\"\"\n" +
            ocrText +
            "\n\"\"\"";


            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        }
            };

            var requestContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );



            var response = await _httpClient.PostAsync(url, requestContent);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var reply = json
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            // ✅ Regex nâng cao bắt JSON lồng nhau chính xác
            var match = Regex.Match(reply, @"\{(?:[^{}]|(?<open>\{)|(?<-open>\}))*\}(?(open)(?!))", RegexOptions.Singleline);
            if (match.Success)
            {
                var jsonPart = match.Value;
                try
                {
                    return JsonSerializer.Deserialize<MetadataResultModel>(jsonPart) ?? new MetadataResultModel();
                }
                catch (JsonException ex)
                {
                    return new MetadataResultModel
                    {
                        Summary = $"Lỗi JSON: {ex.Message}"
                    };
                }
            }
            else
            {
                return new MetadataResultModel
                {
                    Summary = "Không trích xuất được dữ liệu"
                };
            }
        }
        public async Task<bool> IsLikelyOfficialDocument(string ocrText)
        {
            string prompt = $$"""
    Dữ liệu sau đây được trích xuất từ OCR ảnh hoặc PDF:

    "{{ocrText}}"

    Hãy trả lời chỉ một từ duy nhất: "Có" nếu đây là công văn hành chính (có cơ quan ban hành, số hiệu, ngày, trích yếu),
    hoặc "Không" nếu không phải.
    """;

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
            new { parts = new[] { new { text = prompt } } }
        }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var reply = json
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return reply?.Trim().StartsWith("Có", StringComparison.OrdinalIgnoreCase) == true;
        }
        public async Task<SummaryResultModel> SummaryDocument(string ocrText)
        {
            // Corrected raw string literal for 'prompt'
            // We use {ocrText} to directly embed the content of the ocrText variable.
            string prompt =
            $"Bạn là hệ thống AI. Hãy phân tích dữ liệu OCR tiếng Việt sau và chỉ trả về nội dung tóm tắt của công văn, không giải thích, không thêm mô tả, không ghi 'Dưới đây là kết quả' hay bất kỳ chữ nào khác." +
            "{\n" +
            "Dữ liệu OCR:\n\"\"\"\n" +
            ocrText +
            "\n\"\"\"";


            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        }
            };

            var requestContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );



            var response = await _httpClient.PostAsync(url, requestContent);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var reply = json
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new SummaryResultModel
            {
                SummaryDocument = reply?.Trim() ?? "Không trích xuất được dữ liệu"
            };
        }

    }
}
