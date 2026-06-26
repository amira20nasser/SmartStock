using SmartStock.Application.Contracts.Auth;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Interfaces;

public interface IJwtTokenService
{
    Task<TokenResult> GenerateTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
