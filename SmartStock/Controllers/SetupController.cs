using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Application.Services.Auth;

namespace SmartStock.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetupController(ISetupService setupService) : ControllerBase
    {
        [HttpGet("status")]
        [AllowAnonymous]
        public async Task<IActionResult> Status()
        {
            bool requireSetup = await setupService.RequireSetupAsync();
            var message = requireSetup
             ? "Setup required: no admin account exists yet."
             : "Setup already completed.";

            return Ok(new ApiSuccessResponse<SetupStatusResponse>
            {
                Data = new SetupStatusResponse { RequireSetup = requireSetup },
                Message = message
            });
        }

        [HttpPost("admin")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateFirstAdmin([FromBody] RegisterRequest request)
        {
            var requireSetup = await setupService.RequireSetupAsync();
            if (!requireSetup)
            {
                return NotFound(new ApiFailureResponse()
                {
                    Errors = [
                        "There is already admin user"    
                    ],
                    Message = "You already setup the account"
                });
            }

            var created = await setupService.TryCreateFirstAdminAsync(request);
           
            return Created(string.Empty,
                new ApiSuccessResponse<AuthResponse>()
                {
                    Data = created,
                    Message = "First admin created successfully."
                }
            );
        }
    }
}
