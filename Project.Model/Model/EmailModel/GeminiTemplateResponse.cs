using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class GeminiTemplateResponse
    {
        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        [JsonPropertyName("htmlBody")]
        public string HtmlBody { get; set; }

        [JsonPropertyName("textBody")]
        public string TextBody { get; set; }

        [JsonPropertyName("suggestedPlaceholders")]
        public List<PlaceholderInfo> SuggestedPlaceholders { get; set; } = new();

        [JsonPropertyName("designNotes")]
        public string DesignNotes { get; set; }

        [JsonPropertyName("fixedErrors")]
        public List<FixedError> FixedErrors { get; set; } = new(); // Thêm mới
    }
}
