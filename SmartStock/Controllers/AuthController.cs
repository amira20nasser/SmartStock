using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Constants;
using System.Security.Claims;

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
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status500InternalServerError)]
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
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status500InternalServerError)]

    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if(Request.Headers["X-Client-Type"] == "Web")
        {
            Response.Cookies.Append(
            "refreshToken",
            result.RefreshToken!, 
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.RefreshTokenExpiresAt
            }
            );
            result.RefreshToken = null;
            result.RefreshTokenExpiresAt = null;
        }
        return Ok(
            new ApiSuccessResponse<AuthResponse>()
            {
                Data = result,
                Message = "Logged in successfully."
            }
        );
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("/api/users/{userId}/roles")]
    [ProducesResponseType(typeof(ApiSuccessResponse<AssignRoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiSuccessResponse<AssignRoleResponse>>> AssignRole(
      string userId,
      [FromBody] AssignRoleRequest request)
    {
        request.UserId = userId;

        var response = await _authService.AssignRoleAsync(request);

        return Ok(new ApiSuccessResponse<AssignRoleResponse>
        {
            Data = response,
            Message = "Role assigned successfully."
        });
    }
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiSuccessResponse<RefreshTokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Refresh(RefreshTokenRequest? req)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            refreshToken = req?.Token;
        }

        bool isNullOrEmpty = string.IsNullOrWhiteSpace(refreshToken);
        if (isNullOrEmpty)
            throw new ValidationException("Refresh token is required.");
        var result = await _authService.RefreshToken(new RefreshTokenRequest { Token = refreshToken!});

        if(Request.Headers["X-Client-Type"] == "Web")
        {
            Response.Cookies.Append(
            "refreshToken",
            result.RefreshToken!,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.RefreshTokenExpiresAt
            }
            );

            result.RefreshToken = null;
            result.RefreshTokenExpiresAt = null;
        }
        return Ok(
          new ApiSuccessResponse<RefreshTokenResponse>()
          {
              Data = result,
              Message = "new token generated successfully"
          }
        );
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiFailureResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? request)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            refreshToken = request?.RefreshToken;
        }

        bool isNullOrEmpty = string.IsNullOrWhiteSpace(refreshToken);
        if (isNullOrEmpty && Request.Headers["X-Client-Type"] == "Web")
            throw new UnauthorizedException("You already logged out");
        else if(isNullOrEmpty)
            throw new ValidationException("Refresh token is required.");

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedException("Unauthorized");

        await _authService.LogoutAsync(userId, refreshToken!);

        if (Request.Cookies.ContainsKey("refreshToken"))
        {
            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });
        }

        return NoContent(); 
    }
    
    
}