using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Project.Model.Model.EmailModel;
using HtmlAgilityPack;
using System.Net.Http.Json;

namespace Project.Service.Service.Email.TemplateService
{
    public class GeminiEmailTemplateService : IGeminiEmailTemplateService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<GeminiEmailTemplateService> _logger;

        public GeminiEmailTemplateService(IConfiguration config, ILogger<GeminiEmailTemplateService> logger)
        {
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
            _logger = logger;
        }

        public async Task<GeneratedTemplateResult> GenerateEmailTemplateAsync(GenerateTemplateRequest request)
        {
            try
            {
                var placeholdersInfo = string.Join("\n", request.Placeholders.Select(p =>
                    $"- {p.Key}: {p.Description} (Required: {p.IsRequired}, Sample: {p.SampleValue})"));

                string prompt = $@"
Bạn là chuyên gia thiết kế email template HTML. Hãy tạo một email template HTML chuyên nghiệp dựa trên thông tin sau:

**Thông tin cơ bản:**
- Tên template: {request.Name}
- Mục đích: {request.Description}
- Chủ đề email: {request.Subject}

**Placeholders có sẵn:**
{placeholdersInfo}

**Yêu cầu đặc biệt từ người dùng:**
{request.UserInstructions}

**Yêu cầu kỹ thuật:**
1. Tạo HTML template responsive, tương thích với các email client
2. Sử dụng CSS chuyên nghiệp đẹp lung linh để đảm bảo hiển thị đúng
3. Thay thế các giá trị động bằng placeholder theo format {{{{placeholder_key}}}}
4. Thiết kế giao diện chuyên nghiệp, dễ đọc
5. Bao gồm header, body, footer hợp lý
6. Sử dụng màu sắc phù hợp với tone của email
7. Đảm bảo HTML syntax đúng, không có thẻ mở không đóng
8. Tất cả placeholder phải có format chính xác {{{{key}}}}

**Trả về JSON theo định dạng:**
{{
  ""subject"": ""Subject line với placeholders nếu cần"",
  ""htmlBody"": ""HTML template hoàn chỉnh"",
  ""textBody"": ""Phiên bản text thuần (fallback)"",
  ""suggestedPlaceholders"": [
    {{
      ""key"": ""placeholder_key"",
      ""description"": ""Mô tả"",
      ""isRequired"": true,
      ""sampleValue"": ""Giá trị mẫu""
    }}
  ],
  ""designNotes"": ""Ghi chú về thiết kế""
}}

Hãy tạo template sáng tạo,đẹp, màu sắc, không bị đơn giản quá ,chuyên nghiệp và phù hợp với mục đích sử dụng.";

                var response = await CallGeminiAPI(prompt);
                return ParseGeminiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating email template with Gemini");
                return new GeneratedTemplateResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Lỗi khi tạo template: {ex.Message}"
                };
            }
        }

        public async Task<GeneratedTemplateResult> RefineTemplateAsync(RefineTemplateRequest request)
        {
            try
            {
                string prompt = $@"
Bạn đang giúp tôi cải thiện email template HTML hiện tại.

**Template hiện tại:**
Subject: {request.CurrentSubject}
HTML Body: {request.CurrentHtmlBody}

**Yêu cầu cải thiện:**
{request.RefinementInstructions}

**Placeholders cần giữ nguyên:**
{string.Join(", ", request.ExistingPlaceholders.Select(p => p.Key))}

**Yêu cầu kỹ thuật:**
1. Đảm bảo HTML syntax đúng, không có thẻ mở không đóng
2. Giữ nguyên tất cả placeholder format {{{{key}}}}
3. Không làm mất các placeholder đã có
4. Cải thiện theo yêu cầu nhưng vẫn đảm bảo tương thích email client

Hãy cải thiện template theo yêu cầu và trả về JSON theo định dạng tương tự như trước.
Đảm bảo không làm mất các placeholder đã có và giữ nguyên cấu trúc cơ bản nếu không được yêu cầu thay đổi.";

                var response = await CallGeminiAPI(prompt);
                return ParseGeminiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refining email template with Gemini");
                return new GeneratedTemplateResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Lỗi khi cải thiện template: {ex.Message}"
                };
            }
        }

        public async Task<HtmlValidationResult> ValidateHtmlTemplateAsync(ValidateHtmlRequest request)
        {
            try
            {
                var validationResult = new HtmlValidationResult
                {
                    IsValid = true,
                    Errors = new List<HtmlValidationError>(),
                    Warnings = new List<HtmlValidationWarning>(),
                    Suggestions = new List<string>()
                };

                // 1. Validate HTML Syntax using HtmlAgilityPack
                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(request.HtmlContent);

                // Check for parsing errors
                if (htmlDoc.ParseErrors != null && htmlDoc.ParseErrors.Any())
                {
                    validationResult.IsValid = false;
                    foreach (var error in htmlDoc.ParseErrors)
                    {
                        validationResult.Errors.Add(new HtmlValidationError
                        {
                            Type = "HTML_SYNTAX_ERROR",
                            Message = $"Lỗi HTML syntax: {error.Reason}",
                            Line = error.Line,
                            Column = error.LinePosition,
                            Suggestion = "Kiểm tra lại cú pháp HTML, đảm bảo các thẻ được đóng đúng cách"
                        });
                    }
                }

                // 2. Validate Placeholder Format
                var placeholderErrors = ValidatePlaceholders(request.HtmlContent, request.ExpectedPlaceholders);
                validationResult.Errors.AddRange(placeholderErrors);
                if (placeholderErrors.Any())
                {
                    validationResult.IsValid = false;
                }

                // 3. Check for Email Client Compatibility Issues
                var compatibilityWarnings = CheckEmailClientCompatibility(request.HtmlContent);
                validationResult.Warnings.AddRange(compatibilityWarnings);

                // 4. Check for Missing Required Elements
                var missingElements = CheckRequiredEmailElements(htmlDoc);
                validationResult.Warnings.AddRange(missingElements);

                // 5. Generate suggestions
                validationResult.Suggestions = GenerateSuggestions(validationResult);

                return validationResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating HTML template");
                return new HtmlValidationResult
                {
                    IsValid = false,
                    Errors = new List<HtmlValidationError>
                    {
                        new HtmlValidationError
                        {
                            Type = "VALIDATION_ERROR",
                            Message = $"Lỗi khi validate template: {ex.Message}",
                            Suggestion = "Vui lòng kiểm tra lại HTML template"
                        }
                    }
                };
            }
        }

        public async Task<GeneratedTemplateResult> FixHtmlTemplateAsync(FixHtmlRequest request)
        {
            try
            {
                var errorsDescription = string.Join("\n", request.ValidationErrors.Select(e =>
                    $"- {e.Type}: {e.Message} (Dòng {e.Line}, Cột {e.Column})"));

                string prompt = $@"
Bạn là chuyên gia sửa lỗi HTML email template. Hãy sửa các lỗi trong template sau:

**HTML Template hiện tại:**
{request.CurrentHtmlContent}

**Các lỗi cần sửa:**
{errorsDescription}

**Placeholders cần giữ nguyên:**
{string.Join(", ", request.RequiredPlaceholders)}

**Yêu cầu sửa lỗi:**
1. Sửa tất cả lỗi HTML syntax
2. Đảm bảo tất cả placeholder có format đúng {{{{key}}}}
3. Giữ nguyên nội dung và design, chỉ sửa lỗi kỹ thuật
4. Đảm bảo tương thích với email client
5. Không thay đổi logic hiển thị

**Trả về JSON theo định dạng:**
{{
  ""subject"": ""Subject đã được sửa lỗi (nếu có)"",
  ""htmlBody"": ""HTML template đã được sửa lỗi"",
  ""textBody"": ""Text version"",
  ""fixedErrors"": [
    {{
      ""errorType"": ""Loại lỗi đã sửa"",
      ""description"": ""Mô tả cách sửa"",
      ""before"": ""Code trước khi sửa"",
      ""after"": ""Code sau khi sửa""
    }}
  ],
  ""designNotes"": ""Ghi chú về những gì đã được sửa""
}}

Hãy sửa lỗi một cách cẩn thận và giải thích rõ ràng những gì đã được thay đổi.";

                var response = await CallGeminiAPI(prompt);
                return ParseGeminiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fixing HTML template with Gemini");
                return new GeneratedTemplateResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Lỗi khi sửa template: {ex.Message}"
                };
            }
        }

        private List<HtmlValidationError> ValidatePlaceholders(string htmlContent, List<string> expectedPlaceholders)
        {
            var errors = new List<HtmlValidationError>();

            // Regex để tìm tất cả placeholder patterns
            var placeholderPattern = @"\{\{([^}]*)\}\}";
            var matches = Regex.Matches(htmlContent, placeholderPattern);

            var foundPlaceholders = new HashSet<string>();

            foreach (Match match in matches)
            {
                var fullMatch = match.Value;
                var placeholderKey = match.Groups[1].Value.Trim();

                // Check for malformed placeholders
                if (string.IsNullOrEmpty(placeholderKey))
                {
                    errors.Add(new HtmlValidationError
                    {
                        Type = "EMPTY_PLACEHOLDER",
                        Message = $"Placeholder rỗng: {fullMatch}",
                        Suggestion = "Placeholder phải có tên, ví dụ: {{user_name}}"
                    });
                    continue;
                }

                // Check for invalid characters in placeholder
                if (!Regex.IsMatch(placeholderKey, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
                {
                    errors.Add(new HtmlValidationError
                    {
                        Type = "INVALID_PLACEHOLDER_FORMAT",
                        Message = $"Placeholder không hợp lệ: {fullMatch}",
                        Suggestion = "Placeholder chỉ được chứa chữ cái, số và dấu gạch dưới, bắt đầu bằng chữ cái hoặc dấu gạch dưới"
                    });
                    continue;
                }

                foundPlaceholders.Add(placeholderKey);
            }

            // Check for missing expected placeholders
            if (expectedPlaceholders != null)
            {
                foreach (var expected in expectedPlaceholders)
                {
                    if (!foundPlaceholders.Contains(expected))
                    {
                        errors.Add(new HtmlValidationError
                        {
                            Type = "MISSING_PLACEHOLDER",
                            Message = $"Thiếu placeholder bắt buộc: {expected}",
                            Suggestion = $"Thêm placeholder {{{{ {expected} }}}} vào template"
                        });
                    }
                }
            }

            // Check for malformed bracket patterns
            var malformedPatterns = new[]
            {
                @"\{[^{]", // Single opening brace
                @"[^}]\}", // Single closing brace
                @"\{\{\{", // Triple opening brace
                @"\}\}\}", // Triple closing brace
            };

            foreach (var pattern in malformedPatterns)
            {
                var malformedMatches = Regex.Matches(htmlContent, pattern);
                foreach (Match match in malformedMatches)
                {
                    errors.Add(new HtmlValidationError
                    {
                        Type = "MALFORMED_PLACEHOLDER",
                        Message = $"Placeholder sai format tại: {match.Value}",
                        Suggestion = "Placeholder phải có format {{key}}, kiểm tra số lượng dấu ngoặc nhọn"
                    });
                }
            }

            return errors;
        }

        private List<HtmlValidationWarning> CheckEmailClientCompatibility(string htmlContent)
        {
            var warnings = new List<HtmlValidationWarning>();

            // Check for CSS that might not work in email clients
            if (htmlContent.Contains("position: absolute") || htmlContent.Contains("position: fixed"))
            {
                warnings.Add(new HtmlValidationWarning
                {
                    Type = "CSS_COMPATIBILITY",
                    Message = "CSS position absolute/fixed có thể không hoạt động trong một số email client",
                    Suggestion = "Sử dụng table-based layout thay vì positioning"
                });
            }

            if (htmlContent.Contains("display: flex") || htmlContent.Contains("display: grid"))
            {
                warnings.Add(new HtmlValidationWarning
                {
                    Type = "CSS_COMPATIBILITY",
                    Message = "CSS Flexbox/Grid có thể không được hỗ trợ trong một số email client cũ",
                    Suggestion = "Sử dụng table layout để đảm bảo tương thích"
                });
            }

            if (htmlContent.Contains("@media"))
            {
                warnings.Add(new HtmlValidationWarning
                {
                    Type = "CSS_COMPATIBILITY",
                    Message = "Media queries có thể không hoạt động trong một số email client",
                    Suggestion = "Test kỹ trên các email client khác nhau"
                });
            }

            return warnings;
        }

        private List<HtmlValidationWarning> CheckRequiredEmailElements(HtmlDocument doc)
        {
            var warnings = new List<HtmlValidationWarning>();

            // Check for missing alt text on images
            var images = doc.DocumentNode.SelectNodes("//img");
            if (images != null)
            {
                foreach (var img in images)
                {
                    if (string.IsNullOrEmpty(img.GetAttributeValue("alt", "")))
                    {
                        warnings.Add(new HtmlValidationWarning
                        {
                            Type = "ACCESSIBILITY",
                            Message = "Hình ảnh thiếu thuộc tính alt",
                            Suggestion = "Thêm alt text cho tất cả hình ảnh để cải thiện accessibility"
                        });
                    }
                }
            }

            // Check for missing title
            var title = doc.DocumentNode.SelectSingleNode("//title");
            if (title == null)
            {
                warnings.Add(new HtmlValidationWarning
                {
                    Type = "SEO",
                    Message = "Thiếu thẻ <title>",
                    Suggestion = "Thêm thẻ <title> trong <head> để cải thiện hiển thị"
                });
            }

            return warnings;
        }

        private List<string> GenerateSuggestions(HtmlValidationResult result)
        {
            var suggestions = new List<string>();

            if (result.Errors.Any(e => e.Type == "MALFORMED_PLACEHOLDER"))
            {
                suggestions.Add("Kiểm tra tất cả placeholder có format đúng {{key}}");
                suggestions.Add("Sử dụng tên placeholder có ý nghĩa như {{user_name}}, {{order_date}}");
            }

            if (result.Errors.Any(e => e.Type == "HTML_SYNTAX_ERROR"))
            {
                suggestions.Add("Sử dụng HTML validator để kiểm tra lỗi cú pháp");
                suggestions.Add("Đảm bảo tất cả thẻ HTML được đóng đúng cách");
            }

            if (result.Warnings.Any(w => w.Type == "CSS_COMPATIBILITY"))
            {
                suggestions.Add("Test email template trên nhiều email client khác nhau");
                suggestions.Add("Sử dụng inline CSS thay vì external stylesheet");
            }

            return suggestions;
        }

        private async Task<string> CallGeminiAPI(string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    topK = 40,
                    topP = 0.95,
                    maxOutputTokens = 8192,
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
        }

        private GeneratedTemplateResult ParseGeminiResponse(string response)
        {
            try
            {
                // Tìm JSON trong response
                var jsonPattern = @"\{(?:[^{}]|(?<open>\{)|(?<-open>\}))*\}(?(open)(?!))";
                var match = Regex.Match(response, jsonPattern, RegexOptions.Singleline);

                if (match.Success)
                {
                    var jsonPart = match.Value;
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var result = JsonSerializer.Deserialize<GeminiTemplateResponse>(jsonPart, options);

                    return new GeneratedTemplateResult
                    {
                        IsSuccess = true,
                        Subject = result.Subject,
                        HtmlBody = result.HtmlBody,
                        TextBody = result.TextBody,
                        SuggestedPlaceholders = result.SuggestedPlaceholders ?? new List<PlaceholderInfo>(),
                        DesignNotes = result.DesignNotes,
                        FixedErrors = result.FixedErrors ?? new List<FixedError>()
                    };
                }
                else
                {
                    return new GeneratedTemplateResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Không thể parse response từ Gemini. Response: " + response.Substring(0, Math.Min(200, response.Length))
                    };
                }
            }
            catch (Exception ex)
            {
                return new GeneratedTemplateResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Lỗi parse JSON: {ex.Message}"
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
