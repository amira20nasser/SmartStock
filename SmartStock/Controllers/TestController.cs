using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SmartStock.Application.Settings;

namespace SmartStock.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        private readonly JWTOptions _jwt;
        public TestController(IOptions<JWTOptions> options)
        {
            _jwt = options.Value;
        }
        [HttpGet("getJwt")]
        public IActionResult GetJWTOptions()
        {

            return Ok(new { _jwt});
        }
    }
}
