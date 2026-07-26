using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.DTOs.Auth
{
    public class LogoutRequest
    {
        public string? RefreshToken { get; set; }
    }
}
