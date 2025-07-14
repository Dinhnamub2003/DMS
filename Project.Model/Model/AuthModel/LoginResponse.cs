using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Project.Model.Model.AuthModel
{
    public class LoginResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        // ✅ Auth API trả về "data", không phải "userData"
        [JsonPropertyName("data")]
        public UserDataFromAuth UserData { get; set; }
    }

}
