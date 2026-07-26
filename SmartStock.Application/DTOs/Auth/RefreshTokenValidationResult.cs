using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.DTOs.Auth
{
    public class RefreshTokenValidationResult
    {
        public string RefreshToken { get; set; }
        public string UserId { get; set; } = default!;
        public DateTime ExpiresAt { get; set; } 
    }
}
