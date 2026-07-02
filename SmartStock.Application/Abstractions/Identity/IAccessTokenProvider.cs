using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Entities.Auth;

namespace SmartStock.Application.Abstractions.Identity;

public interface IAccessTokenProvider
{
    Task<AccessTokenResult> GenerateAccessTokenAsync(ApplicationUser user);
    
}
