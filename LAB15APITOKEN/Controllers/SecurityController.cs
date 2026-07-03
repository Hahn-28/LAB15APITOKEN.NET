using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LAB15APITOKEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        private readonly IConfiguration _config;

        public SecurityController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("createtoken")]
        [AllowAnonymous]
        public IActionResult CreateToken([FromBody] UserLogin login)
        {
            if (login.Username == "admin" && login.Password == "admin")
                return Ok(new { token = GenerateToken("admin") });
            if (login.Username == "vendedor" && login.Password == "vendedor")
                return Ok(new { token = GenerateToken("vendedor") });

            return Unauthorized();
        }

        private string GenerateToken(string role)
        {
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, role),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public record UserLogin(string Username, string Password);
}