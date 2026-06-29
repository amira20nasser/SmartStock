using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.DTOs.Auth
{
    public sealed class RefreshTokenResult
    {
        public string Token { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
    }
}
