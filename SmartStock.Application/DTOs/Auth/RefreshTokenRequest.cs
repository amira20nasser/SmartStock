using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SmartStock.Application.DTOs.Auth
{
    public class RefreshTokenRequest
    {
        [JsonPropertyName("refreshToken")]
        public string Token { get; set; } = default!;
    }
}
