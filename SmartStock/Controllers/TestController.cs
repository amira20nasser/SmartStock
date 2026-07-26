using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SmartStock.Configurations;
using SmartStock.Domain.Configurations;

namespace SmartStock.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController(IOptions<JwtOptions> options) : ControllerBase
    {
        private readonly JwtOptions _jwt = options.Value;

        [HttpGet("getJwt")]
        public IActionResult GetJWTOptions()
        {

            return Ok(new { _jwt});
        }
    }
}
