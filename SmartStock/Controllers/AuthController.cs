using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiSuccessResponse<AuthResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return Created(string.Empty,
           new ApiSuccessResponse<AuthResponse>()
           {
               Data = result,
               Message = "User registered successfully."
           }
       );
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiSuccessResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        return Ok(
            new ApiSuccessResponse<AuthResponse>()
            {
                Data = result,
                Message = "Login successful."
            }
        );
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("assign-role")]
    [ProducesResponseType(typeof(ApiSuccessResponse<AssignRoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
    {
        var result = await _authService.AssignRoleAsync(request);
        return Ok(
            new ApiSuccessResponse<AssignRoleResponse>()
            {
                Data = result,
                Message = "Role assigned successfully."
            }
        );
    }
}