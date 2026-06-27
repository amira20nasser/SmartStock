using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Abstractions.Identity;

public interface IJwtProvider
{
    Task<AccessTokenResult> GenerateTokenAsync(ApplicationUser user);
}
