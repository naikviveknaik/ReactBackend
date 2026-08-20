using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Tobacoo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {

        // Simple demo user
        private const string DemoUsername = "test@test.com";
        private const string DemoPassword = "123456";

        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("post-fake-login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.email == DemoUsername && request.Password == DemoPassword)
            {
               
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, request.email)
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? string.Empty));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: null,
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }

            // Return token as null if credentials do not match
            return Ok(new { token = (string?)null });
        }

    }

    public class LoginRequest
    {
        public string email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
