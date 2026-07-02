using AutoMapper;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Domain.Exceptions;

namespace SmartStock.Application.Services.Auth;

public sealed class AuthService(IIdentityService identityService, IAccessTokenProvider jwtTokenService, IMapper mapper) : IAuthService
{
    private readonly IIdentityService _identityService = identityService;
    private readonly IAccessTokenProvider _jwtTokenService = jwtTokenService;
    private readonly IMapper _mapper = mapper;

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _identityService.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new ConflictException("Email is already exists.");

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var createResult = await _identityService.CreateUserAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ValidationException(createResult.Errors.Select(error => error.Description));
        }

        var assignRoleResult = await _identityService.AddToRoleAsync(user, Roles.User);
        if (!assignRoleResult.Succeeded)
        {
            throw new ValidationException(assignRoleResult.Errors.Select(error => error.Description));
        }

        var roles = await _identityService.GetRolesAsync(user);
        var token = await _jwtTokenService.GenerateAccessTokenAsync(user);

        var response = _mapper.Map<AuthResponse>(user);
        response.Token = token.Token;
        response.ExpiresAt = token.ExpiresAt;
        response.Roles = roles;
        return response;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _identityService.FindByEmailAsync(request.Email);

        if (user is null || !await _identityService.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedException("Invalid email or password.");

        var roles = await _identityService.GetRolesAsync(user);
        var token = await _jwtTokenService.GenerateAccessTokenAsync(user);

        var response = _mapper.Map<AuthResponse>(user);
        response.Token = token.Token;
        response.ExpiresAt = token.ExpiresAt;
        response.Roles = roles;
        return response;
    }

    public async Task<AssignRoleResponse> AssignRoleAsync(AssignRoleRequest request)
    {
        var user = await _identityService.FindByIdAsync(request.UserId) ?? throw new NotFoundException("User was not found.");

        if (!await _identityService.RoleExistsAsync(request.RoleName))
            throw new NotFoundException("Role was not found.");

        if (await _identityService.IsInRoleAsync(user, request.RoleName))
            throw new ConflictException($"User is already assigned to role '{request.RoleName}'.");

        var assignResult = await _identityService.AddToRoleAsync(user, request.RoleName);
        if (!assignResult.Succeeded)
        {
            throw new ValidationException(assignResult.Errors.Select(error => error.Description));
        }

        var response = _mapper.Map<AssignRoleResponse>(user);
        response.AssignedRole = request.RoleName;
        return response;
    }
}
