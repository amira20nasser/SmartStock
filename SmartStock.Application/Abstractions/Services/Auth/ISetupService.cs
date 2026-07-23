using SmartStock.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Abstractions.Services.Auth
{
    public interface ISetupService
    {
        Task<bool> RequireSetupAsync();
        Task<AuthResponse> TryCreateFirstAdminAsync(RegisterRequest request);
    }

}
