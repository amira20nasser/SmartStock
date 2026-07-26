using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Enums;

namespace SmartStock.Controllers;

[Route("api/admin")]
[ApiController]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminController(IAuthService authService, IIdentityService identityService) : ControllerBase
{
    [HttpGet("users/pending")]
    public async Task<IActionResult> GetPendingRegistrations()
    {
        var users = await identityService.GetUsers();
        var pendingUsers = users
            .Where(user => user.AccountStatus == AccountStatus.Pending)
            .Select(user => new { user.Id, user.FirstName, user.LastName, user.UserName, user.Email })
            .ToList();

        return Ok(new ApiSuccessResponse<object>
        {
            Data = pendingUsers,
            Message = "Pending registrations retrieved successfully."
        });
    }

    [HttpPost("users/{id}/approve")]
    public async Task<IActionResult> ApproveRegistration(string id, [FromBody] AssignRoleRequest request)
    {
        request.UserId = id;
        var result = await authService.ApproveRegistrationAsync(request);
        return Ok(new ApiSuccessResponse<AssignRoleResponse>
        {
            Data = result,
            Message = "Registration approved successfully."
        });
    }

    [HttpPost("users/{id}/reject")]
    public async Task<IActionResult> RejectRegistration(string id)
    {
        await authService.RejectRegistrationAsync(id);
        return NoContent();
    }
}
