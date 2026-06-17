using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;

namespace SmartStock.Application.Abstractions;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<Result<AssignRoleResponse>> AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken = default);
}
